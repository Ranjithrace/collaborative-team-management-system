using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class Channel
    {
        public int Id { get; set; }

        public int WorkspaceId { get; set; }

        public string Name { get; set; } = string.Empty;

        public Workspace Workspace { get; set; } = null!;

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}