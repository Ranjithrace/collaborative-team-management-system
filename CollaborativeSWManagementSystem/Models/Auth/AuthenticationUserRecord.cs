namespace CollaborativeSWManagementSystem.Models.Auth
{
    public class AuthenticationUserRecord
    {
        public int Id { get; init; }

        public string Username { get; init; } = string.Empty;

        public string PasswordHash { get; init; } = string.Empty;

        /// <summary>
        /// Legacy global account role retained for authentication/seed compatibility only.
        /// Workspace-specific permissions must use WorkspaceMembership.Role /
        /// selected-workspace role instead of this value.
        /// </summary>
        public string Role { get; init; } = string.Empty;

        public bool RequiresPasswordChange { get; init; }
    }
}
