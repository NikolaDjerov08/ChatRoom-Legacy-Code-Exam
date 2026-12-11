using System.Security.Claims;

namespace ChatRoom.WebApp.Claims
{
    public static class ClaimsExtensions
    {
        /// <summary>Gets the id of a signed-in user.</summary>
        public static string Id(this ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new InvalidOperationException("The current user is not signed in.");
    }
}
