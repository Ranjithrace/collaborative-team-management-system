using System;
using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Legacy global role retained for compatibility with older seed data,
        /// authentication records, and fallback display when no selected workspace
        /// context is available.
        /// 
        /// Workspace-specific permissions must use WorkspaceMembership.Role.
        /// Do not use this field as the source of truth for workspace, channel,
        /// membership, message moderation, workspace lifecycle, or password-reset permissions.
        /// </summary>
        public string Role { get; set; } = string.Empty;

        public bool RequiresPasswordChange { get; set; }

        public DateTimeOffset? PasswordResetRequestedAt { get; set; }


        public string? ThemePreference { get; set; }

        public string? ThemeCustomColorsJson { get; set; }

        public ICollection<Message> Messages { get; set; } = new List<Message>();

        public ICollection<WorkspaceMembership> WorkspaceMemberships { get; set; } = new List<WorkspaceMembership>();

        public ICollection<WorkspaceAccessRequest> WorkspaceAccessRequests { get; set; } = new List<WorkspaceAccessRequest>();
    }
}
