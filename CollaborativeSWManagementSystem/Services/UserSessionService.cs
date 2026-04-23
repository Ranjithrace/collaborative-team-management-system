using System.Text.Json;
using CollaborativeSWManagementSystem.Models.Auth;
using Microsoft.AspNetCore.Http;

namespace CollaborativeSWManagementSystem.Services
{
    public class UserSessionService : IUserSessionService
    {
        private const string AuthenticatedUserSessionKey = "AuthenticatedUser";

        public void SetAuthenticatedUser(HttpContext httpContext, AuthenticatedUserSession user)
        {
            var serializedUser = JsonSerializer.Serialize(user);
            httpContext.Session.SetString(AuthenticatedUserSessionKey, serializedUser);
        }

        public AuthenticatedUserSession? GetAuthenticatedUser(HttpContext httpContext)
        {
            var serializedUser = httpContext.Session.GetString(AuthenticatedUserSessionKey);

            if (string.IsNullOrWhiteSpace(serializedUser))
            {
                return null;
            }

            return JsonSerializer.Deserialize<AuthenticatedUserSession>(serializedUser);
        }

        public bool IsAuthenticated(HttpContext httpContext)
        {
            return GetAuthenticatedUser(httpContext) is not null;
        }

        public void ClearAuthenticatedUser(HttpContext httpContext)
        {
            httpContext.Session.Remove(AuthenticatedUserSessionKey);
        }
    }
}