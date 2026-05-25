namespace CollaborativeSWManagementSystem.Models.Auth
{
    public class AuthenticatedUserSession
    {
        public int UserId { get; init; }

        public string Username { get; init; } = string.Empty;

        public bool RequiresPasswordChange { get; init; }
    }
}
