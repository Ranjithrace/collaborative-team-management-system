namespace CollaborativeSWManagementSystem.Models.Auth
{
    public class AuthenticationUserRecord
    {
        public string Username { get; init; } = string.Empty;

        public string Role { get; set; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }
}