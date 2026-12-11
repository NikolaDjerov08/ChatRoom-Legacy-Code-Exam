using ChatRoom.Services.Models;

namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        /// <summary>Posts a message to a room the user is a member of.</summary>
        Task<OperationStatus> CreateMessageAsync(int chatRoomId, string userId, string content);
    }
}
