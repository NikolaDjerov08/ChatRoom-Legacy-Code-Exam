using ChatRoom.Services.Models;
using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        /// <summary>Gets the messages and members of a room the user belongs to.</summary>
        Task<OperationResult<ChatRoomDetailsModel>> GetChatDetailsAsync(int chatRoomId, string userId);

        /// <summary>Gets a room that the user owns, for editing or deleting it.</summary>
        Task<OperationResult<ChatRoomModel>> GetOwnedChatRoomAsync(int chatRoomId, string userId);

        /// <summary>Creates a room owned by the user and makes the owner its first member.</summary>
        Task<int> CreateChatRoomAsync(string name, string ownerId);

        Task<OperationStatus> EditChatRoomAsync(int chatRoomId, string userId, string name);

        Task<OperationStatus> DeleteChatRoomAsync(int chatRoomId, string userId);
    }
}
