using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class Workspace
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<Channel> Channels { get; set; } = new List<Channel>();

        public ICollection<Message> Messages { get; set; } = new List<Message>();

        public ICollection<WorkspaceMembership> WorkspaceMemberships { get; set; } = new List<WorkspaceMembership>();

        public ICollection<WorkspaceAccessRequest> WorkspaceAccessRequests { get; set; } = new List<WorkspaceAccessRequest>();

        public ICollection<CustomWorkspaceDisplayRole> CustomDisplayRoles { get; set; } = new List<CustomWorkspaceDisplayRole>();
    }
}
