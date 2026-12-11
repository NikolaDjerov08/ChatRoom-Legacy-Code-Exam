using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Models.Home
{
    public class HomeModel
    {
        public IReadOnlyList<ChatRoomModel> ChatRooms { get; init; } = [];
    }
}
