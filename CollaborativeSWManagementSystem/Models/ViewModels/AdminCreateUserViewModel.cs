using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class AdminCreateUserViewModel
    {
        public string Username { get; set; } = string.Empty;

        public string InitialPassword { get; set; } = string.Empty;

        public WorkspaceRole WorkspaceRole { get; set; } = WorkspaceRole.Member;
    }
}