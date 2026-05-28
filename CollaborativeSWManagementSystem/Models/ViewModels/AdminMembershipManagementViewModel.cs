using System;
using System.Collections.Generic;
using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class AdminMembershipManagementViewModel
    {
        public int WorkspaceId { get; set; }

        public string WorkspaceName { get; set; } = string.Empty;

        public int AuthenticatedUserId { get; set; }

        public WorkspaceRole? SelectedWorkspaceRole { get; set; }

        public List<AdminMembershipMemberViewModel> Members { get; set; } = new();

        public List<AdminMembershipPendingRequestViewModel> PendingRequests { get; set; } = new();

        public List<AddableWorkspaceUserViewModel> AddableUsers { get; set; } = new();

        public AdminCreateUserViewModel AdminCreateUser { get; set; } = new();
    }

    public class AdminMembershipMemberViewModel
    {
        public int MembershipId { get; set; }

        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public WorkspaceRole Role { get; set; }

        public bool RequiresPasswordChange { get; set; }

        public DateTimeOffset? PasswordResetRequestedAt { get; set; }
    }

    public class AdminMembershipPendingRequestViewModel
    {
        public int RequestId { get; set; }

        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public DateTimeOffset RequestedAt { get; set; }
    }

    public class AddableWorkspaceUserViewModel
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;
    }
}