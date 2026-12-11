using Microsoft.AspNetCore.Identity;

namespace ChatRoom.Data
{
    public class ChatUser : IdentityUser
    {
        public ICollection<ChatRoom> IsOwnerOf { get; init; } = new HashSet<ChatRoom>();

        public ICollection<ChatRoomUser> IsMemberOf { get; init; } = new HashSet<ChatRoomUser>();

        public ICollection<Message> Messages { get; init; } = new HashSet<Message>();
    }
}
