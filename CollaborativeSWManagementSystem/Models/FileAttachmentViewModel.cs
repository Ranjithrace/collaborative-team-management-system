namespace CollaborativeSWManagementSystem.Models
{
    public class FileAttachmentViewModel
    {
        public int Id { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        public string ContentType { get; set; } = string.Empty;

        public string UploadedBy { get; set; } = string.Empty;

        public DateTimeOffset UploadedAt { get; set; }

        public bool IsImage =>
            ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);

        public string FileSizeDisplay
        {
            get
            {
                if (FileSizeBytes >= 1024 * 1024)
                {
                    return $"{FileSizeBytes / 1024d / 1024d:0.##} MB";
                }

                if (FileSizeBytes >= 1024)
                {
                    return $"{FileSizeBytes / 1024d:0.##} KB";
                }

                return $"{FileSizeBytes} bytes";
            }
        }
    }
}