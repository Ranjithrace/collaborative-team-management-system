using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Models
{
    public class WorkspaceSelectionContext
    {
        public List<Workspace> AvailableWorkspaces { get; set; } = new();

        public Workspace? SelectedWorkspace { get; set; }

        public WorkspaceRole? SelectedWorkspaceRole { get; set; }

        public bool HasAvailableWorkspaces => AvailableWorkspaces.Count > 0;
    }
}