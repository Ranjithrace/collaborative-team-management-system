using System;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class Message
    {
        public int Id { get; set; }

        public int ChannelId { get; set; }

        public int AuthorId { get; set; }

        public string Content { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }

        public Channel Channel { get; set; } = null!;

        public User Author { get; set; } = null!;
    }
}