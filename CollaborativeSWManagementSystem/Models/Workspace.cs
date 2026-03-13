using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Models
{
    public class Workspace
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public List<Channel> Channels { get; set; } = new List<Channel>();
    }
}