using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class WorkspaceAccessRequestViewModel
    {
        public int? SelectedWorkspaceId { get; set; }
        public List<WorkspaceAccessRequestOptionViewModel> RequestableWorkspaces { get; set; } = new();
    }

    public class WorkspaceAccessRequestOptionViewModel
    {
        public int WorkspaceId { get; set; }
        public string WorkspaceName { get; set; } = string.Empty;
    }
}