using CollaborativeSWManagementSystem.Models.Auth;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IAuthenticationService
    {
        bool VerifyCredentials(string username, string password);
        AuthenticationUserRecord? GetUserByUsername(string username);
    }
}