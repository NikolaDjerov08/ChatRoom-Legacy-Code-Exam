using System.ComponentModel.DataAnnotations;

namespace ChatRoom.Data
{
    using static DataConstants;

    public class ChatRoom
    {
        [Key]
        public int Id { get; init; }

        [Required]
        [MaxLength(MaxRoomName)]
        public string Name { get; set; } = null!;

        [Required]
        public string OwnerId { get; set; } = null!;

        public ChatUser Owner { get; init; } = null!;

        public ICollection<ChatRoomUser> Members { get; init; } = new HashSet<ChatRoomUser>();

        public ICollection<Message> Messages { get; init; } = new HashSet<Message>();
    }
}
