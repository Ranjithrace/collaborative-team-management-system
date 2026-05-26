using System;
using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class CustomWorkspaceDisplayRole
    {
        public int Id { get; set; }

        public int WorkspaceId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ColorHex { get; set; } = "#2563EB";

        public DateTimeOffset CreatedAt { get; set; }

        public Workspace Workspace { get; set; } = null!;

        public ICollection<WorkspaceMembership> WorkspaceMemberships { get; set; } = new List<WorkspaceMembership>();
    }
}
