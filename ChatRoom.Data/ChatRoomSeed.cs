using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Data
{
    /// <summary>
    /// Demonstration data applied when the database is created.
    /// Identifiers and stamps are fixed so the seeded model is stable between runs.
    /// </summary>
    public static class ChatRoomSeed
    {
        public const string GuestUserId = "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e";
        public const string GuestTwoUserId = "a3e0f0b6-4c38-4b4c-9a33-3f2b5f0d8a11";
        public const string MariaUserId = "c7a1f2d4-9b6e-4a0f-8d3c-5e2f1b7a9c40";

        public const int LondonChatRoomId = 1;
        public const int UniChatRoomId = 2;

        public static void SeedDatabase(ModelBuilder builder)
        {
            var hasher = new PasswordHasher<ChatUser>();

            ChatUser guest = CreateUser(hasher, GuestUserId, "guest", "guest@mail.com");
            ChatUser guestTwo = CreateUser(hasher, GuestTwoUserId, "guest2", "guest2@mail.com");
            ChatUser maria = CreateUser(hasher, MariaUserId, "maria", "maria@mail.com");

            builder.Entity<ChatUser>().HasData(guest, guestTwo, maria);

            builder.Entity<ChatRoom>().HasData(
                new ChatRoom { Id = LondonChatRoomId, Name = "Our Journey to London", OwnerId = GuestUserId },
                new ChatRoom { Id = UniChatRoomId, Name = "Informatics University Group", OwnerId = GuestTwoUserId });

            builder.Entity<Message>().HasData(
                new Message { Id = 1, Content = "Hello Guest Two", OwnerId = GuestUserId, ChatRoomId = LondonChatRoomId },
                new Message { Id = 2, Content = "Hello Guest!", OwnerId = GuestTwoUserId, ChatRoomId = LondonChatRoomId },
                new Message { Id = 3, Content = "We need to finish building this app!", OwnerId = GuestUserId, ChatRoomId = UniChatRoomId });

            builder.Entity<ChatRoomUser>().HasData(
                new ChatRoomUser { ChatRoomId = LondonChatRoomId, ChatUserId = GuestUserId },
                new ChatRoomUser { ChatRoomId = LondonChatRoomId, ChatUserId = GuestTwoUserId },
                new ChatRoomUser { ChatRoomId = UniChatRoomId, ChatUserId = GuestUserId },
                new ChatRoomUser { ChatRoomId = UniChatRoomId, ChatUserId = GuestTwoUserId });
        }

        private static ChatUser CreateUser(IPasswordHasher<ChatUser> hasher, string id, string userName, string email)
        {
            var user = new ChatUser
            {
                Id = id,
                UserName = userName,
                NormalizedUserName = userName.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
                SecurityStamp = id,
                ConcurrencyStamp = id,
            };

            // Demonstration accounts use the username as the password.
            user.PasswordHash = hasher.HashPassword(user, userName);

            return user;
        }
    }
}
