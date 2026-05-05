using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class Workspace
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<WorkspaceMembership> WorkspaceMemberships { get; set; } = new List<WorkspaceMembership>();
    }
}