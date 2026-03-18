using System;

namespace CollaborativeSWManagementSystem.Models
{
    public class Message
    {
        public int Id { get; set; }

        public string Author { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }
    }
}