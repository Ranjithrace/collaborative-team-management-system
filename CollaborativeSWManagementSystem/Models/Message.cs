using System;

namespace CollaborativeSWManagementSystem.Models
{
    public class Message
    {
        public int Id { get; set; }

        public int WorkspaceId { get; set; }

        public int ChannelId { get; set; }

        public string Author { get; set; } = string.Empty;

        public AuthorRank Rank { get; set; } = AuthorRank.User;

        public string Content { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }

        public int AuthorUserId { get; set; }

        public DateTime? EditedAt { get; set; }

        public bool CanEdit { get; set; }

        public bool CanDelete { get; set; }

        public List<FileAttachmentViewModel> Attachments { get; set; } = new();
    }
}