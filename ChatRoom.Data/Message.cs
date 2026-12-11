using System.ComponentModel.DataAnnotations;

namespace ChatRoom.Data
{
    using static DataConstants;

    public class Message
    {
        [Key]
        public int Id { get; init; }

        [Required]
        [MaxLength(MaxMessageContent)]
        public string Content { get; set; } = null!;

        public int ChatRoomId { get; set; }

        public ChatRoom ChatRoom { get; init; } = null!;

        [Required]
        public string OwnerId { get; set; } = null!;

        public ChatUser Owner { get; init; } = null!;
    }
}
