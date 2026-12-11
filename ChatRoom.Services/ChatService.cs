using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<OperationResult<ChatRoomDetailsModel>> GetChatDetailsAsync(int chatRoomId, string userId)
        {
            ChatRoomDetailsModel? details = await this.dbContext.ChatRooms
                .AsNoTracking()
                .Where(r => r.Id == chatRoomId)
                .Select(r => new ChatRoomDetailsModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    OwnerId = r.OwnerId,
                    Messages = r.Messages
                        .OrderBy(m => m.Id)
                        .Select(m => new MessageModel
                        {
                            Content = m.Content,
                            Owner = m.Owner.UserName!,
                        })
                        .ToList(),
                    Members = r.Members
                        .Select(m => m.ChatUser.UserName!)
                        .OrderBy(name => name)
                        .ToList(),
                })
                .FirstOrDefaultAsync();

            if (details is null)
            {
                return OperationResult<ChatRoomDetailsModel>.Failure(OperationStatus.RoomNotFound);
            }

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cu => cu.ChatRoomId == chatRoomId && cu.ChatUserId == userId);

            return isMember
                ? OperationResult<ChatRoomDetailsModel>.Success(details)
                : OperationResult<ChatRoomDetailsModel>.Failure(OperationStatus.Forbidden);
        }

        public async Task<OperationResult<ChatRoomModel>> GetOwnedChatRoomAsync(int chatRoomId, string userId)
        {
            ChatRoomModel? room = await this.dbContext.ChatRooms
                .AsNoTracking()
                .Where(r => r.Id == chatRoomId)
                .Select(r => new ChatRoomModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    OwnerId = r.OwnerId,
                    OwnerName = r.Owner.UserName!,
                })
                .FirstOrDefaultAsync();

            if (room is null)
            {
                return OperationResult<ChatRoomModel>.Failure(OperationStatus.RoomNotFound);
            }

            return room.OwnerId == userId
                ? OperationResult<ChatRoomModel>.Success(room)
                : OperationResult<ChatRoomModel>.Failure(OperationStatus.Forbidden);
        }

        public async Task<int> CreateChatRoomAsync(string name, string ownerId)
        {
            var room = new Data.ChatRoom
            {
                Name = name,
                OwnerId = ownerId,
            };

            // The owner is always a member, so the room and the membership are saved together.
            room.Members.Add(new ChatRoomUser { ChatUserId = ownerId });

            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            return room.Id;
        }

        public async Task<OperationStatus> EditChatRoomAsync(int chatRoomId, string userId, string name)
        {
            Data.ChatRoom? room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);

            OperationStatus status = RoomAccess.CheckOwnership(room, userId);
            if (status != OperationStatus.Success)
            {
                return status;
            }

            room!.Name = name;
            await this.dbContext.SaveChangesAsync();

            return OperationStatus.Success;
        }

        public async Task<OperationStatus> DeleteChatRoomAsync(int chatRoomId, string userId)
        {
            // Loading the dependents lets EF remove them on every provider,
            // not only on databases that cascade deletes themselves.
            Data.ChatRoom? room = await this.dbContext.ChatRooms
                .Include(r => r.Members)
                .Include(r => r.Messages)
                .AsSplitQuery()
                .FirstOrDefaultAsync(r => r.Id == chatRoomId);

            OperationStatus status = RoomAccess.CheckOwnership(room, userId);
            if (status != OperationStatus.Success)
            {
                return status;
            }

            this.dbContext.ChatRooms.Remove(room!);
            await this.dbContext.SaveChangesAsync();

            return OperationStatus.Success;
        }
    }
}
