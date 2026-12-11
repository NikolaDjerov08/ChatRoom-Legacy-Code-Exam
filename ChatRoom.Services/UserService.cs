using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;
using ChatRoom.Services.Models.User;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<OperationResult<RoomUsersModel>> GetUsersToAddAsync(int chatRoomId, string ownerId)
        {
            Data.ChatRoom? room = await this.FindRoomAsync(chatRoomId);

            OperationStatus status = RoomAccess.CheckOwnership(room, ownerId);
            if (status != OperationStatus.Success)
            {
                return OperationResult<RoomUsersModel>.Failure(status);
            }

            List<UserModel> users = await this.dbContext.Users
                .AsNoTracking()
                .Where(u => !u.IsMemberOf.Any(cu => cu.ChatRoomId == chatRoomId))
                .OrderBy(u => u.UserName)
                .Select(u => new UserModel { Id = u.Id, UserName = u.UserName! })
                .ToListAsync();

            return OperationResult<RoomUsersModel>.Success(CreateModel(room!, users));
        }

        public async Task<OperationResult<RoomUsersModel>> GetUsersToRemoveAsync(int chatRoomId, string ownerId)
        {
            Data.ChatRoom? room = await this.FindRoomAsync(chatRoomId);

            OperationStatus status = RoomAccess.CheckOwnership(room, ownerId);
            if (status != OperationStatus.Success)
            {
                return OperationResult<RoomUsersModel>.Failure(status);
            }

            List<UserModel> users = await this.dbContext.ChatRoomsUsers
                .AsNoTracking()
                .Where(cu => cu.ChatRoomId == chatRoomId && cu.ChatUserId != ownerId)
                .Select(cu => cu.ChatUser)
                .OrderBy(u => u.UserName)
                .Select(u => new UserModel { Id = u.Id, UserName = u.UserName! })
                .ToListAsync();

            return OperationResult<RoomUsersModel>.Success(CreateModel(room!, users));
        }

        public async Task<OperationStatus> AddUserToRoomAsync(int chatRoomId, string userId, string ownerId)
        {
            Data.ChatRoom? room = await this.FindRoomAsync(chatRoomId);

            OperationStatus status = RoomAccess.CheckOwnership(room, ownerId);
            if (status != OperationStatus.Success)
            {
                return status;
            }

            if (!await this.dbContext.Users.AnyAsync(u => u.Id == userId))
            {
                return OperationStatus.UserNotFound;
            }

            if (await this.IsMemberAsync(chatRoomId, userId))
            {
                return OperationStatus.AlreadyMember;
            }

            this.dbContext.ChatRoomsUsers.Add(new ChatRoomUser
            {
                ChatRoomId = chatRoomId,
                ChatUserId = userId,
            });

            try
            {
                await this.dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // The composite key rejects a membership added concurrently by another request.
                return OperationStatus.AlreadyMember;
            }

            return OperationStatus.Success;
        }

        public async Task<OperationStatus> RemoveUserFromRoomAsync(int chatRoomId, string userId, string ownerId)
        {
            Data.ChatRoom? room = await this.FindRoomAsync(chatRoomId);

            OperationStatus status = RoomAccess.CheckOwnership(room, ownerId);
            if (status != OperationStatus.Success)
            {
                return status;
            }

            if (userId == room!.OwnerId)
            {
                return OperationStatus.CannotRemoveOwner;
            }

            if (!await this.dbContext.Users.AnyAsync(u => u.Id == userId))
            {
                return OperationStatus.UserNotFound;
            }

            ChatRoomUser? membership = await this.dbContext.ChatRoomsUsers
                .FirstOrDefaultAsync(cu => cu.ChatRoomId == chatRoomId && cu.ChatUserId == userId);

            if (membership is null)
            {
                return OperationStatus.NotMember;
            }

            this.dbContext.ChatRoomsUsers.Remove(membership);
            await this.dbContext.SaveChangesAsync();

            return OperationStatus.Success;
        }

        private Task<Data.ChatRoom?> FindRoomAsync(int chatRoomId)
            => this.dbContext.ChatRooms
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == chatRoomId);

        private Task<bool> IsMemberAsync(int chatRoomId, string userId)
            => this.dbContext.ChatRoomsUsers
                .AnyAsync(cu => cu.ChatRoomId == chatRoomId && cu.ChatUserId == userId);

        private static RoomUsersModel CreateModel(Data.ChatRoom room, IReadOnlyList<UserModel> users)
            => new()
            {
                RoomId = room.Id,
                RoomName = room.Name,
                Users = users,
            };
    }
}
