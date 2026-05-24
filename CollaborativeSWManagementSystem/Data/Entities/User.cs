using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public bool RequiresPasswordChange { get; set; }

        public ICollection<Message> Messages { get; set; } = new List<Message>();

        public ICollection<WorkspaceMembership> WorkspaceMemberships { get; set; } = new List<WorkspaceMembership>();

        public ICollection<WorkspaceAccessRequest> WorkspaceAccessRequests { get; set; } = new List<WorkspaceAccessRequest>();
    }
}