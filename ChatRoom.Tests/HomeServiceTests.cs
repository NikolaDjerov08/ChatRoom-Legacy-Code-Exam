using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Home;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService = null!;

        [SetUp]
        public void SetUp()
        {
            this.homeService = new HomeService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            HomeModel model = await this.homeService.GetUserChatRoomsAsync(this.testDb.GuestUser.Id);

            Assert.That(model.ChatRooms, Has.Count.EqualTo(2));
            Assert.Multiple(() =>
            {
                Assert.That(model.ChatRooms[0].Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
                Assert.That(model.ChatRooms[0].Name, Is.EqualTo(this.testDb.LondonChatRoom.Name));
                Assert.That(model.ChatRooms[0].OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
                Assert.That(model.ChatRooms[0].OwnerName, Is.EqualTo(this.testDb.GuestUser.UserName));
                Assert.That(model.ChatRooms[1].Id, Is.EqualTo(this.testDb.UniChatRoom.Id));
                Assert.That(model.ChatRooms[1].OwnerName, Is.EqualTo(this.testDb.GuestUserTwo.UserName));
            });
        }

        [Test]
        public async Task Test_GetUserRooms_UserWithoutRooms_ReturnsEmpty()
        {
            HomeModel model = await this.homeService.GetUserChatRoomsAsync(this.testDb.UserMaria.Id);

            Assert.That(model.ChatRooms, Is.Empty);
        }
    }
}
