namespace ChatRoom.Services.Models.User
{
    /// <summary>
    /// A chat room together with the users that can be added to or removed from it.
    /// </summary>
    public class RoomUsersModel
    {
        public int RoomId { get; init; }

        public string RoomName { get; init; } = string.Empty;

        public IReadOnlyList<UserModel> Users { get; init; } = [];
    }
}
