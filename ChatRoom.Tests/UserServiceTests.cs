using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;
using ChatRoom.Services.Models.User;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService = null!;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
        }

        private int LondonId => this.testDb.LondonChatRoom.Id;

        private string OwnerId => this.testDb.GuestUser.Id;

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            OperationResult<RoomUsersModel> result = await this.userService.GetUsersToAddAsync(this.LondonId, this.OwnerId);

            Assert.That(result.IsSuccess, Is.True);
            Assert.Multiple(() =>
            {
                Assert.That(result.Value!.RoomId, Is.EqualTo(this.LondonId));
                Assert.That(result.Value.RoomName, Is.EqualTo(this.testDb.LondonChatRoom.Name));
                Assert.That(result.Value.Users.Select(u => u.Id), Is.EqualTo(new[] { this.testDb.UserMaria.Id }));
            });
        }

        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            string mariaId = this.testDb.UserMaria.Id;

            OperationStatus status = await this.userService.AddUserToRoomAsync(this.LondonId, mariaId, this.OwnerId);

            Assert.That(status, Is.EqualTo(OperationStatus.Success));
            await using var verification = this.CreateVerificationContext();
            Assert.That(
                await verification.ChatRoomsUsers.AnyAsync(cu => cu.ChatRoomId == this.LondonId && cu.ChatUserId == mariaId),
                Is.True);

            OperationResult<RoomUsersModel> candidates = await this.userService.GetUsersToAddAsync(this.LondonId, this.OwnerId);
            Assert.That(candidates.Value!.Users, Is.Empty);
        }

        [Test]
        public async Task Test_AddUserToRoom_ExistingMember_DoesNotDuplicate()
        {
            string memberId = this.testDb.GuestUserTwo.Id;

            OperationStatus status = await this.userService.AddUserToRoomAsync(this.LondonId, memberId, this.OwnerId);

            Assert.That(status, Is.EqualTo(OperationStatus.AlreadyMember));
            await using var verification = this.CreateVerificationContext();
            Assert.That(
                await verification.ChatRoomsUsers.CountAsync(cu => cu.ChatRoomId == this.LondonId && cu.ChatUserId == memberId),
                Is.EqualTo(1));
        }

        [Test]
        public async Task Test_AddUserToRoom_NonOwner_IsForbidden()
        {
            string mariaId = this.testDb.UserMaria.Id;

            OperationStatus status =
                await this.userService.AddUserToRoomAsync(this.LondonId, mariaId, this.testDb.GuestUserTwo.Id);

            Assert.That(status, Is.EqualTo(OperationStatus.Forbidden));
            await using var verification = this.CreateVerificationContext();
            Assert.That(await verification.ChatRoomsUsers.AnyAsync(cu => cu.ChatUserId == mariaId), Is.False);
        }

        [Test]
        public async Task Test_AddUserToRoom_MissingUser_ReturnsUserNotFound()
        {
            OperationStatus status = await this.userService.AddUserToRoomAsync(this.LondonId, "no-such-user", this.OwnerId);

            Assert.That(status, Is.EqualTo(OperationStatus.UserNotFound));
            await using var verification = this.CreateVerificationContext();
            Assert.That(await verification.ChatRoomsUsers.CountAsync(), Is.EqualTo(4));
        }

        [Test]
        public async Task Test_AddUserToRoom_MissingRoom_ReturnsRoomNotFound()
        {
            OperationStatus status =
                await this.userService.AddUserToRoomAsync(999, this.testDb.UserMaria.Id, this.OwnerId);

            Assert.That(status, Is.EqualTo(OperationStatus.RoomNotFound));
            await using var verification = this.CreateVerificationContext();
            Assert.That(await verification.ChatRoomsUsers.CountAsync(), Is.EqualTo(4));
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
        {
            OperationResult<RoomUsersModel> result =
                await this.userService.GetUsersToRemoveAsync(this.LondonId, this.OwnerId);

            Assert.That(result.IsSuccess, Is.True);
            // The owner is a member but cannot be removed, so only the other member is listed.
            Assert.That(result.Value!.Users.Select(u => u.Id), Is.EqualTo(new[] { this.testDb.GuestUserTwo.Id }));
        }

        [Test]
        public async Task Test_GetUsersToManage_NonOwnerOrMissingRoom_Fails()
        {
            string nonOwnerId = this.testDb.GuestUserTwo.Id;

            OperationResult<RoomUsersModel> addAsNonOwner = await this.userService.GetUsersToAddAsync(this.LondonId, nonOwnerId);
            OperationResult<RoomUsersModel> removeAsNonOwner = await this.userService.GetUsersToRemoveAsync(this.LondonId, nonOwnerId);
            OperationResult<RoomUsersModel> missingRoom = await this.userService.GetUsersToAddAsync(999, this.OwnerId);

            Assert.Multiple(() =>
            {
                Assert.That(addAsNonOwner.Status, Is.EqualTo(OperationStatus.Forbidden));
                Assert.That(removeAsNonOwner.Status, Is.EqualTo(OperationStatus.Forbidden));
                Assert.That(missingRoom.Status, Is.EqualTo(OperationStatus.RoomNotFound));
            });
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            string memberId = this.testDb.GuestUserTwo.Id;

            OperationStatus status = await this.userService.RemoveUserFromRoomAsync(this.LondonId, memberId, this.OwnerId);

            Assert.That(status, Is.EqualTo(OperationStatus.Success));
            await using var verification = this.CreateVerificationContext();
            Assert.Multiple(async () =>
            {
                Assert.That(
                    await verification.ChatRoomsUsers.AnyAsync(cu => cu.ChatRoomId == this.LondonId && cu.ChatUserId == memberId),
                    Is.False);
                // Membership in other rooms is untouched.
                Assert.That(
                    await verification.ChatRoomsUsers.AnyAsync(cu => cu.ChatRoomId == this.testDb.UniChatRoom.Id && cu.ChatUserId == memberId),
                    Is.True);
            });
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_NonOwner_IsForbidden()
        {
            // GuestUserTwo is a member of London but not its owner.
            OperationStatus status =
                await this.userService.RemoveUserFromRoomAsync(this.LondonId, this.OwnerId, this.testDb.GuestUserTwo.Id);

            Assert.That(status, Is.EqualTo(OperationStatus.Forbidden));
            await using var verification = this.CreateVerificationContext();
            Assert.That(await verification.ChatRoomsUsers.CountAsync(), Is.EqualTo(4));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_Owner_CannotBeRemoved()
        {
            OperationStatus status = await this.userService.RemoveUserFromRoomAsync(this.LondonId, this.OwnerId, this.OwnerId);

            Assert.That(status, Is.EqualTo(OperationStatus.CannotRemoveOwner));
            await using var verification = this.CreateVerificationContext();
            Assert.That(await verification.ChatRoomsUsers.CountAsync(), Is.EqualTo(4));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_NonMemberOrMissingUser_Fails()
        {
            OperationStatus notMember =
                await this.userService.RemoveUserFromRoomAsync(this.LondonId, this.testDb.UserMaria.Id, this.OwnerId);
            OperationStatus missingUser =
                await this.userService.RemoveUserFromRoomAsync(this.LondonId, "no-such-user", this.OwnerId);
            OperationStatus missingRoom =
                await this.userService.RemoveUserFromRoomAsync(999, this.testDb.GuestUserTwo.Id, this.OwnerId);

            Assert.Multiple(() =>
            {
                Assert.That(notMember, Is.EqualTo(OperationStatus.NotMember));
                Assert.That(missingUser, Is.EqualTo(OperationStatus.UserNotFound));
                Assert.That(missingRoom, Is.EqualTo(OperationStatus.RoomNotFound));
            });
            await using var verification = this.CreateVerificationContext();
            Assert.That(await verification.ChatRoomsUsers.CountAsync(), Is.EqualTo(4));
        }
    }
}
