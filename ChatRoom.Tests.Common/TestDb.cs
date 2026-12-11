using ChatRoom.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Tests.Common
{
    /// <summary>
    /// An isolated in-memory database with two rooms and three users:
    /// GuestUser owns LondonChatRoom, GuestUserTwo owns UniChatRoom,
    /// both are members of both rooms, and UserMaria is in no room.
    /// </summary>
    public class TestDb
    {
        private readonly string uniqueDbName = $"ChatRoom-TestDb-{Guid.NewGuid()}";

        public TestDb()
        {
            this.SeedDatabase();
        }

        public ChatUser GuestUser { get; private set; } = null!;

        public ChatUser GuestUserTwo { get; private set; } = null!;

        public ChatUser UserMaria { get; private set; } = null!;

        public Data.ChatRoom LondonChatRoom { get; private set; } = null!;

        public Data.ChatRoom UniChatRoom { get; private set; } = null!;

        public ApplicationDbContext CreateDbContext()
        {
            DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(this.uniqueDbName)
                .Options;

            return new ApplicationDbContext(options, seedDb: false);
        }

        private void SeedDatabase()
        {
            using ApplicationDbContext dbContext = this.CreateDbContext();
            var hasher = new PasswordHasher<ChatUser>();

            this.GuestUser = CreateUser(hasher, "guest", "guest@mail.com");
            this.GuestUserTwo = CreateUser(hasher, "guestTwo", "guestTwo@mail.com");
            this.UserMaria = CreateUser(hasher, "Maria", "maria@mail.com");
            dbContext.Users.AddRange(this.GuestUser, this.GuestUserTwo, this.UserMaria);

            this.LondonChatRoom = new Data.ChatRoom
            {
                Id = 1,
                Name = "Our Journey to London",
                OwnerId = this.GuestUser.Id,
            };

            this.UniChatRoom = new Data.ChatRoom
            {
                Id = 2,
                Name = "Informatics University Group",
                OwnerId = this.GuestUserTwo.Id,
            };
            dbContext.ChatRooms.AddRange(this.LondonChatRoom, this.UniChatRoom);

            dbContext.ChatRoomsUsers.AddRange(
                new ChatRoomUser { ChatRoomId = this.LondonChatRoom.Id, ChatUserId = this.GuestUser.Id },
                new ChatRoomUser { ChatRoomId = this.LondonChatRoom.Id, ChatUserId = this.GuestUserTwo.Id },
                new ChatRoomUser { ChatRoomId = this.UniChatRoom.Id, ChatUserId = this.GuestUser.Id },
                new ChatRoomUser { ChatRoomId = this.UniChatRoom.Id, ChatUserId = this.GuestUserTwo.Id });

            dbContext.SaveChanges();
        }

        private static ChatUser CreateUser(IPasswordHasher<ChatUser> hasher, string userName, string email)
        {
            var user = new ChatUser
            {
                UserName = userName,
                NormalizedUserName = userName.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
            };
            user.PasswordHash = hasher.HashPassword(user, userName);

            return user;
        }
    }
}
