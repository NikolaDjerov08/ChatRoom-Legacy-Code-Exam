using ChatRoom.Services.Models;

using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    public abstract class BaseController : Controller
    {
        protected const string ErrorKey = "Error";

        /// <summary>
        /// Maps a failed service operation to an HTTP response.
        /// Access failures keep the application's original 401 response.
        /// </summary>
        protected IActionResult Failure(OperationStatus status)
            => status switch
            {
                OperationStatus.RoomNotFound or OperationStatus.UserNotFound => this.NotFound(),
                OperationStatus.Forbidden => this.Unauthorized(),
                _ => this.BadRequest(),
            };
    }
}
