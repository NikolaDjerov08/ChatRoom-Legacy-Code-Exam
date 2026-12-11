using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.User;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : BaseController
    {
        private readonly IChatService chatService;
        private readonly IUserService userService;

        public ChatRoomController(IChatService chatService, IUserService userService)
        {
            this.chatService = chatService;
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            OperationResult<ChatRoomDetailsModel> result =
                await this.chatService.GetChatDetailsAsync(id, this.User.Id());

            return result.IsSuccess ? this.View(result.Value) : this.Failure(result.Status);
        }

        [HttpGet]
        public IActionResult Create()
            => this.View(new ChatRoomFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.chatService.CreateChatRoomAsync(model.Name, this.User.Id());

            return this.RedirectToHome();
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            OperationResult<ChatRoomModel> result =
                await this.chatService.GetOwnedChatRoomAsync(id, this.User.Id());

            return result.IsSuccess ? this.View(result.Value) : this.Failure(result.Status);
        }

        [HttpPost]
        [ActionName(nameof(Delete))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            OperationStatus status = await this.chatService.DeleteChatRoomAsync(id, this.User.Id());

            return status == OperationStatus.Success ? this.RedirectToHome() : this.Failure(status);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            OperationResult<ChatRoomModel> result =
                await this.chatService.GetOwnedChatRoomAsync(id, this.User.Id());

            if (!result.IsSuccess)
            {
                return this.Failure(result.Status);
            }

            return this.View(new ChatRoomFormModel { Name = result.Value!.Name });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                // Check access before showing the form again, so a non-owner never sees it.
                OperationResult<ChatRoomModel> access =
                    await this.chatService.GetOwnedChatRoomAsync(id, this.User.Id());

                return access.IsSuccess ? this.View(model) : this.Failure(access.Status);
            }

            OperationStatus status = await this.chatService.EditChatRoomAsync(id, this.User.Id(), model.Name);

            return status == OperationStatus.Success ? this.RedirectToHome() : this.Failure(status);
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            OperationResult<RoomUsersModel> result =
                await this.userService.GetUsersToAddAsync(chatRoomId, this.User.Id());

            return result.IsSuccess ? this.View(result.Value) : this.Failure(result.Status);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUser(int chatRoomId, string userId)
        {
            OperationStatus status =
                await this.userService.AddUserToRoomAsync(chatRoomId, userId, this.User.Id());

            return status switch
            {
                OperationStatus.Success => this.RedirectToRoom(chatRoomId),
                OperationStatus.AlreadyMember =>
                    this.RedirectWithError(nameof(AddUser), chatRoomId, "This user is already a member of the room."),
                _ => this.Failure(status),
            };
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            OperationResult<RoomUsersModel> result =
                await this.userService.GetUsersToRemoveAsync(chatRoomId, this.User.Id());

            return result.IsSuccess ? this.View(result.Value) : this.Failure(result.Status);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveUser(int chatRoomId, string userId)
        {
            OperationStatus status =
                await this.userService.RemoveUserFromRoomAsync(chatRoomId, userId, this.User.Id());

            return status switch
            {
                OperationStatus.Success => this.RedirectToRoom(chatRoomId),
                OperationStatus.NotMember =>
                    this.RedirectWithError(nameof(RemoveUser), chatRoomId, "This user is not a member of the room."),
                OperationStatus.CannotRemoveOwner =>
                    this.RedirectWithError(nameof(RemoveUser), chatRoomId, "The room owner cannot be removed."),
                _ => this.Failure(status),
            };
        }

        private IActionResult RedirectToHome()
            => this.RedirectToAction(nameof(HomeController.Index), "Home");

        private IActionResult RedirectToRoom(int chatRoomId)
            => this.RedirectToAction(nameof(this.Details), new { id = chatRoomId });

        private IActionResult RedirectWithError(string action, int chatRoomId, string error)
        {
            this.TempData[ErrorKey] = error;

            return this.RedirectToAction(action, new { chatRoomId });
        }
    }
}
