using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService = null!;

        [SetUp]
        public void SetUp()
        {
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            var room = this.testDb.LondonChatRoom;
            this.dbContext.Messages.AddRange(
                new Data.Message { Content = "First", ChatRoomId = room.Id, OwnerId = this.testDb.GuestUser.Id },
                new Data.Message { Content = "Second", ChatRoomId = room.Id, OwnerId = this.testDb.GuestUserTwo.Id },
                new Data.Message { Content = "Other room", ChatRoomId = this.testDb.UniChatRoom.Id, OwnerId = this.testDb.GuestUser.Id });
            await this.dbContext.SaveChangesAsync();

            OperationResult<ChatRoomDetailsModel> result =
                await this.chatService.GetChatDetailsAsync(room.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(result.IsSuccess, Is.True);
            ChatRoomDetailsModel details = result.Value!;
            Assert.Multiple(() =>
            {
                Assert.That(details.Id, Is.EqualTo(room.Id));
                Assert.That(details.Name, Is.EqualTo(room.Name));
                Assert.That(details.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
                Assert.That(details.Messages.Select(m => m.Content), Is.EqualTo(new[] { "First", "Second" }));
                Assert.That(details.Messages[1].Owner, Is.EqualTo(this.testDb.GuestUserTwo.UserName));
                Assert.That(details.Members, Is.EquivalentTo(new[]
                {
                    this.testDb.GuestUser.UserName,
                    this.testDb.GuestUserTwo.UserName,
                }));
            });
        }

        [Test]
        public async Task Test_GetChatDetails_NonMember_IsForbidden()
        {
            OperationResult<ChatRoomDetailsModel> result = await this.chatService
                .GetChatDetailsAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id);

            Assert.That(result.Status, Is.EqualTo(OperationStatus.Forbidden));
            Assert.That(result.Value, Is.Null);
        }

        [Test]
        public async Task Test_GetChatDetails_MissingRoom_ReturnsRoomNotFound()
        {
            OperationResult<ChatRoomDetailsModel> result =
                await this.chatService.GetChatDetailsAsync(999, this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(OperationStatus.RoomNotFound));
        }

        [Test]
        public async Task Test_GetOwnedChatRoom_ReturnsRoomOnlyForOwner()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            OperationResult<ChatRoomModel> asOwner =
                await this.chatService.GetOwnedChatRoomAsync(roomId, this.testDb.GuestUser.Id);
            OperationResult<ChatRoomModel> asMember =
                await this.chatService.GetOwnedChatRoomAsync(roomId, this.testDb.GuestUserTwo.Id);

            Assert.Multiple(() =>
            {
                Assert.That(asOwner.IsSuccess, Is.True);
                Assert.That(asOwner.Value!.Name, Is.EqualTo(this.testDb.LondonChatRoom.Name));
                Assert.That(asOwner.Value.OwnerName, Is.EqualTo(this.testDb.GuestUser.UserName));
                Assert.That(asMember.Status, Is.EqualTo(OperationStatus.Forbidden));
            });
        }

        [Test]
        public async Task Test_SaveChatRoom_AddsCorrectly()
        {
            string ownerId = this.testDb.UserMaria.Id;

            int roomId = await this.chatService.CreateChatRoomAsync("Maria's Room", ownerId);

            await using var verification = this.CreateVerificationContext();
            Data.ChatRoom? room = await verification.ChatRooms
                .Include(r => r.Members)
                .FirstOrDefaultAsync(r => r.Id == roomId);

            Assert.That(room, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(room!.Name, Is.EqualTo("Maria's Room"));
                Assert.That(room.OwnerId, Is.EqualTo(ownerId));
                Assert.That(room.Members.Select(m => m.ChatUserId), Is.EqualTo(new[] { ownerId }));
            });
            Assert.That(await verification.ChatRooms.CountAsync(), Is.EqualTo(3));
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesCorrectly()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            this.dbContext.Messages.Add(new Data.Message
            {
                Content = "Bye",
                ChatRoomId = roomId,
                OwnerId = this.testDb.GuestUser.Id,
            });
            await this.dbContext.SaveChangesAsync();

            OperationStatus status = await this.chatService.DeleteChatRoomAsync(roomId, this.testDb.GuestUser.Id);

            Assert.That(status, Is.EqualTo(OperationStatus.Success));
            await using var verification = this.CreateVerificationContext();
            Assert.Multiple(async () =>
            {
                Assert.That(await verification.ChatRooms.AnyAsync(r => r.Id == roomId), Is.False);
                Assert.That(await verification.ChatRoomsUsers.AnyAsync(cu => cu.ChatRoomId == roomId), Is.False);
                Assert.That(await verification.Messages.AnyAsync(m => m.ChatRoomId == roomId), Is.False);
                Assert.That(await verification.ChatRooms.AnyAsync(r => r.Id == this.testDb.UniChatRoom.Id), Is.True);
            });
        }

        [Test]
        public async Task Test_DeleteChatRoom_NonOwner_DoesNotDelete()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            OperationStatus status = await this.chatService.DeleteChatRoomAsync(roomId, this.testDb.GuestUserTwo.Id);

            Assert.That(status, Is.EqualTo(OperationStatus.Forbidden));
            await using var verification = this.CreateVerificationContext();
            Assert.That(await verification.ChatRooms.AnyAsync(r => r.Id == roomId), Is.True);
        }

        [Test]
        public async Task Test_DeleteChatRoom_MissingRoom_ReturnsRoomNotFound()
        {
            OperationStatus status = await this.chatService.DeleteChatRoomAsync(999, this.testDb.GuestUser.Id);

            Assert.That(status, Is.EqualTo(OperationStatus.RoomNotFound));
        }

        [Test]
        public async Task Test_EditChatRoom_ChangesCorrectly()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            OperationStatus status =
                await this.chatService.EditChatRoomAsync(roomId, this.testDb.GuestUser.Id, "Trip to Paris");

            Assert.That(status, Is.EqualTo(OperationStatus.Success));
            await using var verification = this.CreateVerificationContext();
            Data.ChatRoom room = await verification.ChatRooms.SingleAsync(r => r.Id == roomId);
            Assert.That(room.Name, Is.EqualTo("Trip to Paris"));
        }

        [Test]
        public async Task Test_EditChatRoom_NonOwner_DoesNotChange()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            OperationStatus status =
                await this.chatService.EditChatRoomAsync(roomId, this.testDb.GuestUserTwo.Id, "Hacked");

            Assert.That(status, Is.EqualTo(OperationStatus.Forbidden));
            await using var verification = this.CreateVerificationContext();
            Data.ChatRoom room = await verification.ChatRooms.SingleAsync(r => r.Id == roomId);
            Assert.That(room.Name, Is.EqualTo(this.testDb.LondonChatRoom.Name));
        }
    }
}
