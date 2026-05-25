namespace CollaborativeSWManagementSystem.Models.Auth
{
    public class AuthenticationUserRecord
    {
        public int Id { get; init; }

        public string Username { get; init; } = string.Empty;

        public string PasswordHash { get; init; } = string.Empty;

        public string Role { get; init; } = string.Empty;

        public bool RequiresPasswordChange { get; init; }
    }
}