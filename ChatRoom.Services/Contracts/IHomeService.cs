using ChatRoom.Services.Models.Home;

namespace ChatRoom.Services.Contracts
{
    public interface IHomeService
    {
        /// <summary>Gets the rooms the user is a member of.</summary>
        Task<HomeModel> GetUserChatRoomsAsync(string userId);
    }
}
