using CollaborativeSWManagementSystem.Models.Auth;
using Microsoft.AspNetCore.Http;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IUserSessionService
    {
        void SetAuthenticatedUser(HttpContext httpContext, AuthenticatedUserSession user);

        AuthenticatedUserSession? GetAuthenticatedUser(HttpContext httpContext);

        bool IsAuthenticated(HttpContext httpContext);

        void ClearAuthenticatedUser(HttpContext httpContext);
    }
}