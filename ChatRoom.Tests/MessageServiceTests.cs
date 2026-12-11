using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService = null!;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            int roomId = this.testDb.UniChatRoom.Id;
            string userId = this.testDb.GuestUser.Id;

            OperationStatus status = await this.messageService.CreateMessageAsync(roomId, userId, "Hello, group!");

            Assert.That(status, Is.EqualTo(OperationStatus.Success));
            await using var verification = this.CreateVerificationContext();
            Data.Message message = await verification.Messages.SingleAsync();
            Assert.Multiple(() =>
            {
                Assert.That(message.Content, Is.EqualTo("Hello, group!"));
                Assert.That(message.ChatRoomId, Is.EqualTo(roomId));
                Assert.That(message.OwnerId, Is.EqualTo(userId));
            });
        }

        [Test]
        public async Task Test_SaveComment_NonMember_IsForbidden()
        {
            OperationStatus status = await this.messageService
                .CreateMessageAsync(this.testDb.UniChatRoom.Id, this.testDb.UserMaria.Id, "Let me in");

            Assert.That(status, Is.EqualTo(OperationStatus.Forbidden));
            await using var verification = this.CreateVerificationContext();
            Assert.That(await verification.Messages.AnyAsync(), Is.False);
        }

        [Test]
        public async Task Test_SaveComment_MissingRoom_ReturnsRoomNotFound()
        {
            OperationStatus status = await this.messageService
                .CreateMessageAsync(999, this.testDb.GuestUser.Id, "Anyone?");

            Assert.That(status, Is.EqualTo(OperationStatus.RoomNotFound));
            await using var verification = this.CreateVerificationContext();
            Assert.That(await verification.Messages.AnyAsync(), Is.False);
        }
    }
}
