using System.Security.Claims;

namespace UniversityEventManagement.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>Returns the logged-in user's primary key, or 0 if not authenticated.</summary>
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : 0;
        }

        public static string GetDisplayName(this ClaimsPrincipal principal)
            => principal.FindFirstValue(ClaimTypes.Name) ?? "User";
    }
}
