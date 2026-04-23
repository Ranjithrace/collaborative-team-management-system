namespace CollaborativeSWManagementSystem.Models.Auth
{
    public class AuthenticatedUserSession
    {
        public string Username { get; init; } = string.Empty;

        public string Role { get; init; } = string.Empty;
    }
}