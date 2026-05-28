using System;
using System.Collections.Generic;
using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class WorkspaceAccessRequestViewModel
    {
        public int? SelectedWorkspaceId { get; set; }

        public string WorkspaceName { get; set; } = string.Empty;

        public List<WorkspaceAccessRequestOptionViewModel> RequestableWorkspaces { get; set; } = new();

        public List<WorkspaceAccessRequestStatusViewModel> PendingRequests { get; set; } = new();
    }

    public class WorkspaceAccessRequestOptionViewModel
    {
        public int WorkspaceId { get; set; }

        public string WorkspaceName { get; set; } = string.Empty;
    }

    public class WorkspaceAccessRequestStatusViewModel
    {
        public int WorkspaceId { get; set; }

        public string WorkspaceName { get; set; } = string.Empty;

        public WorkspaceAccessRequestStatus Status { get; set; }

        public DateTimeOffset RequestedAt { get; set; }
    }
}