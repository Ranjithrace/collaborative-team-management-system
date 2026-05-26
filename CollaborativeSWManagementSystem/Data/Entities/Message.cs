using System;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class Message
    {
        public int Id { get; set; }

        public int WorkspaceId { get; set; }

        public int ChannelId { get; set; }

        public int AuthorId { get; set; }

        public DateTime? EditedAt { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAt { get; set; }

        public string Content { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }

        public Workspace Workspace { get; set; } = null!;

        public Channel Channel { get; set; } = null!;

        public User Author { get; set; } = null!;

        public ICollection<FileAttachment> FileAttachments { get; set; } = new List<FileAttachment>();
    }
}