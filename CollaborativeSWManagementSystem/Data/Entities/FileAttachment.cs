using System;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class FileAttachment
    {
        public int Id { get; set; }

        public int WorkspaceId { get; set; }

        public int ChannelId { get; set; }

        public int MessageId { get; set; }

        public int UploaderId { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public string StoredFileName { get; set; } = string.Empty;

        public string RelativeStoragePath { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        public string ContentType { get; set; } = string.Empty;

        public DateTimeOffset UploadedAt { get; set; }

        public bool IsDeleted { get; set; }

        public DateTimeOffset? DeletedAt { get; set; }

        public Workspace Workspace { get; set; } = null!;

        public Channel Channel { get; set; } = null!;

        public Message Message { get; set; } = null!;

        public User Uploader { get; set; } = null!;
    }
}