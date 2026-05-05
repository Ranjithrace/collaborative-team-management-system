using CollaborativeSWManagementSystem.Models.Auth;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IAuthenticationService
    {
        AuthenticationUserRecord? Authenticate(string username, string password);

        AuthenticationUserRecord? GetUserByUsername(string username);
    }
}