using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext dbContext;

        public HomeService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<HomeModel> GetUserChatRoomsAsync(string userId)
        {
            List<ChatRoomModel> chatRooms = await this.dbContext.ChatRoomsUsers
                .AsNoTracking()
                .Where(cu => cu.ChatUserId == userId)
                .Select(cu => cu.ChatRoom)
                .OrderBy(r => r.Id)
                .Select(r => new ChatRoomModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    OwnerId = r.OwnerId,
                    OwnerName = r.Owner.UserName!,
                })
                .ToListAsync();

            return new HomeModel { ChatRooms = chatRooms };
        }
    }
}
