namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class AdminCreateUserViewModel
    {
        public string Username { get; set; } = string.Empty;

        public string InitialPassword { get; set; } = string.Empty;

        public Models.WorkspaceRole? WorkspaceRole { get; set; } = Models.WorkspaceRole.Member;
    }
}