using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Models.ChatRoom
{
    public class ChatRoomDetailsModel
    {
        public int Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public string OwnerId { get; init; } = string.Empty;

        public IReadOnlyList<MessageModel> Messages { get; init; } = [];

        public IReadOnlyList<string> Members { get; init; } = [];
    }
}
