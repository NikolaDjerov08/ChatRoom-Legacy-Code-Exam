# ChatRoom Legacy Code Exam

**Student:** Nikola Djerov — **Class:** 12B

ChatRoom is an ASP.NET Core MVC application with registration, login, chat
rooms, room membership and messages. This repository contains the completed
exam solution: the solution was upgraded to .NET 10, the business logic was
extracted into a tested service layer, and room owners can now add and remove
members.

The original exam instructions are in
[docs/05.Working-with-Legacy-Code-Exam.docx](docs/05.Working-with-Legacy-Code-Exam.docx).

## Requirements

- **.NET 10 SDK** (10.0.100 or later; `global.json` rolls forward to the latest
  installed 10.0 feature band). Tested with SDK 10.0.402.
- An IDE that supports .NET 10 (Visual Studio 2026, Rider, or VS Code with
  C# Dev Kit), or just the .NET CLI.
- **SQL Server** for the web application. The default connection string uses
  SQL Server Express LocalDB, which ships with Visual Studio on Windows.
  The tests do **not** need SQL Server.

## Local database setup

The connection string is `DefaultConnection` in
`ChatRoom.WebApp/appsettings.json`:

```text
Server=(localdb)\mssqllocaldb;Database=ChatRoom;Trusted_Connection=True;MultipleActiveResultSets=true
```

The database is created with its demonstration data when the application
starts for the first time; no migration step is needed.

To use another SQL Server instance, override the connection string without
editing the committed file, for example with user secrets:

```text
dotnet user-secrets --project ChatRoom.WebApp set "ConnectionStrings:DefaultConnection" "<your connection string>"
```

If you ran the original starter before, its `ChatRoom` database has seed users
with random ids. Drop it once so it is recreated with the current seed:

```text
sqllocaldb start mssqllocaldb
sqlcmd -S "(localdb)\mssqllocaldb" -Q "DROP DATABASE IF EXISTS ChatRoom"
```

## Build, test and run

From the solution directory:

```text
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
dotnet run --project ChatRoom.WebApp
```

The launch profile listens on `https://localhost:13369` and
`http://localhost:13370`.

Demonstration accounts (the username is also the password):

| Username | Password | Owns |
| --- | --- | --- |
| guest | guest | Our Journey to London |
| guest2 | guest2 | Informatics University Group |
| maria | maria | — (member of no room) |

## Solution structure

| Project | Responsibility |
| --- | --- |
| `ChatRoom.Data` | EF Core entities, `ApplicationDbContext`, seed data |
| `ChatRoom.Services` | Service contracts, implementations and service models |
| `ChatRoom.WebApp` | MVC controllers, form models, views, Identity pages |
| `ChatRoom.Tests.Common` | `TestDb`: an isolated, seeded in-memory database per test |
| `ChatRoom.Tests` | NUnit tests for every service operation |

## Changes

### Upgrade to .NET 10

- All five projects target `net10.0`. Shared settings (target framework,
  nullable reference types, implicit usings) live in `Directory.Build.props`.
- Package versions are managed centrally in `Directory.Packages.props`, so all
  EF Core and ASP.NET Core packages share one version (**10.0.16**). Before, they
  were mixed: EF Core 6.0.11 alongside InMemory 7.0.0.
- Removed packages that were obsolete or unused:
  `Microsoft.AspNetCore.Identity` 2.2.0 (a .NET Core 2 package),
  `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation`,
  `Microsoft.VisualStudio.Web.CodeGeneration.Design`, `Moq`, and the SQL Server
  provider in the data project, which only the web app needs.
- Test packages: NUnit 4.6.1, NUnit3TestAdapter 6.4.0, NUnit.Analyzers 4.15.0,
  Microsoft.NET.Test.Sdk 18.13.0, coverlet.collector 10.1.1.
- `global.json` pins the solution to the .NET 10 SDK.

### Service layer

- Controllers no longer use `ApplicationDbContext`. They call `IChatService`,
  `IHomeService`, `IMessageService` and `IUserService`, which are registered in
  `Program.cs` with a scoped lifetime.
- Services return plain service models (`ChatRoom.Services.Models.*`) instead
  of entities. Operations that can fail return an `OperationStatus` (or an
  `OperationResult<T>` that also carries data). Controllers map the status to
  an HTTP response, keeping the original 401/404 behavior.
- Every database operation is asynchronous and awaited end to end, with no
  `.Result`, `.Wait()` or `Task.Run`.

### Room membership

- **Add User** lists only users who are not members of the room. Posting adds
  the selected user. A duplicate request is rejected, and the composite key
  guards against concurrent duplicates as well.
- **Remove User** lists the room's members except the owner. Posting removes
  the selected membership.
- The service checks that the room exists, the user exists, and the caller
  owns the room. After a change, the room page shows the updated member list.

### Bugs and quality fixes

- **Any signed-in user could post messages to any room**, including rooms they
  do not belong to. Posting now requires membership.
- Deleting a room now removes its memberships and messages on every database
  provider, not only on providers that cascade deletes themselves.
- `ApplicationDbContext` called `EnsureCreated()` in its constructor, on every
  request. The database is now created once, at startup.
- The seed generated new random user ids on each run. Ids and stamps are now
  fixed.
- The room page ran a nested `Users.Find()` inside a LINQ projection and
  returned messages in an undefined order. Messages are now ordered.
- The home page decided ownership by comparing usernames. It now compares the
  owner's id.
- `TestDb` named databases after `DateTime.Now.Ticks`, so two tests could share
  a database, and it blocked on async calls with `.Wait()`. It now uses a GUID
  and seeds synchronously.
- All POST actions validate the anti-forgery token.
- Views: fixed broken `<p>` markup and the `.bg-light` class typo. The scroll
  script no longer crashes when a room has no messages. Removed inline styles
  and the `addClass.js` script, which threw on every navbar toggle because it
  looked for a nonexistent `<aside>`. Removed the unused `_ChatRoomPartial`.
- The Identity pages loaded validation scripts from a 404 path and from the
  retired `ajax.aspnetcdn.com` CDN. They now use the app's own copies.
- Nullable reference types are enabled in every project, and the solution
  builds with no warnings.
- Validation messages now state both limits. The room name message only
  mentioned the minimum, and the message error said "a minimum length of 1"
  for an empty message.

### Other changes

- **Data model:** every relationship is configured explicitly. `ChatRoomUser`
  gained a `ChatRoom` navigation property, the composite key no longer uses a
  renamed anonymous member, and collections are initialised in place instead
  of in constructors. `DataConstants` and `ChatRoomSeed` are static classes.
- **Controllers:** a shared `BaseController` maps a failed service result to
  404 or 401. The Delete POST action takes only the room id instead of binding
  a whole model. The repeated owner checks that each action wrote by hand are
  gone, because the services do them.
- **Membership pages:** the room owner cannot be removed. Add User and
  Remove User show an error message when a request is rejected, and both pages
  have a "Back to room" link.
- **Pages:** the room page shows the room name. The Delete page asks for
  confirmation and has a Cancel button. Members and user lists are sorted
  alphabetically, and messages are shown in the order they were sent.
- **Startup:** removed the unused `AddHttpClient()`. A missing connection
  string now fails at startup with a clear error message.
- **Identity pages:** cleaned up for nullable reference types. The Register
  page's `OnGetAsync` returned `void`, so it was renamed to `OnGet`.
- **Project settings:** the `UserSecretsId` left over from the TaskBoard
  project now names ChatRoom. The tests reference the service project instead
  of the web app.

### Tests

27 NUnit tests cover room details, creation, editing and deletion; a user's
rooms; message creation; candidate lists for adding and removing members;
successful additions and removals; duplicate additions; missing rooms and
users; and non-owner attempts. Each test runs against its own in-memory
database and asserts on returned data or on the persisted state, read through
a fresh `DbContext`.

## Source

Original teaching material: SoftUni / Software University, Software Engineering
course, Working with Legacy Code exam skeleton. The original ChatRoom project
is at <https://github.com/SoftUni/ChatRoom>. Existing third-party license files
are retained in `ChatRoom.WebApp/wwwroot/lib`.
