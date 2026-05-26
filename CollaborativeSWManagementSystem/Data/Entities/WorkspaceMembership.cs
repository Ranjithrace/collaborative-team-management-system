using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class WorkspaceMembership
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int WorkspaceId { get; set; }

        public WorkspaceRole Role { get; set; } = WorkspaceRole.Member;

        public int? CustomDisplayRoleId { get; set; }

        public User User { get; set; } = null!;

        public Workspace Workspace { get; set; } = null!;

        public CustomWorkspaceDisplayRole? CustomDisplayRole { get; set; }
    }
}
