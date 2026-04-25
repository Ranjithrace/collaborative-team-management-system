using CollaborativeSWManagementSystem.Models;
using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class Channel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}