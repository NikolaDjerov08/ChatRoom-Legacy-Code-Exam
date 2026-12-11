using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.Message;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class MessagesController : BaseController
    {
        private readonly IMessageService messageService;

        public MessagesController(IMessageService messageService)
        {
            this.messageService = messageService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int chatRoomId, MessageFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                this.TempData[ErrorKey] = this.ModelState.Values
                    .SelectMany(entry => entry.Errors)
                    .Select(error => error.ErrorMessage)
                    .FirstOrDefault();

                return this.RedirectToRoom(chatRoomId);
            }

            OperationStatus status = await this.messageService
                .CreateMessageAsync(chatRoomId, this.User.Id(), model.NewMessage);

            return status == OperationStatus.Success
                ? this.RedirectToRoom(chatRoomId)
                : this.Failure(status);
        }

        private IActionResult RedirectToRoom(int chatRoomId)
            => this.RedirectToAction(nameof(ChatRoomController.Details), "ChatRoom", new { id = chatRoomId });
    }
}
