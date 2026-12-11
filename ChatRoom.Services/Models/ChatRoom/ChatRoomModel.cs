namespace ChatRoom.Services.Models.ChatRoom
{
    public class ChatRoomModel
    {
        public int Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public string OwnerId { get; init; } = string.Empty;

        public string OwnerName { get; init; } = string.Empty;
    }
}
