using ChatRoom.Services.Models;
using ChatRoom.Services.Models.User;

namespace ChatRoom.Services.Contracts
{
    /// <summary>
    /// Room membership management. Every operation is allowed only to the room owner.
    /// </summary>
    public interface IUserService
    {
        /// <summary>Gets the users who are not yet members of the room.</summary>
        Task<OperationResult<RoomUsersModel>> GetUsersToAddAsync(int chatRoomId, string ownerId);

        /// <summary>Gets the room's members that can be removed (everyone except the owner).</summary>
        Task<OperationResult<RoomUsersModel>> GetUsersToRemoveAsync(int chatRoomId, string ownerId);

        Task<OperationStatus> AddUserToRoomAsync(int chatRoomId, string userId, string ownerId);

        Task<OperationStatus> RemoveUserFromRoomAsync(int chatRoomId, string userId, string ownerId);
    }
}
