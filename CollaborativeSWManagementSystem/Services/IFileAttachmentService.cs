using CollaborativeSWManagementSystem.Models;
using Microsoft.AspNetCore.Http;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IFileAttachmentService
    {
        long MaxUploadBytes { get; }

        Task<MessageActionResult> UploadAsync(
            IFormFile uploadedFile,
            int workspaceId,
            int channelId,
            int uploaderUserId);

        FileAttachmentOpenResult GetOpenResult(
            int attachmentId,
            int workspaceId,
            int actingUserId);

        MessageActionResult DeleteAttachment(
            int attachmentId,
            int workspaceId,
            int actingUserId);
    }

    public class FileAttachmentOpenResult
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string PhysicalPath { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public string DownloadFileName { get; set; } = string.Empty;

        public int? ChannelId { get; set; }
    }
}