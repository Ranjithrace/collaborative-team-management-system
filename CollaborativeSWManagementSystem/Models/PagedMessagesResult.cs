using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Models
{
    public class PagedMessagesResult
    {
        public List<Message> Messages { get; set; } = new();

        public int LoadedCount { get; set; }

        public bool HasOlderMessages { get; set; }
    }
}