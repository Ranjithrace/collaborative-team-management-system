using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Data.Entities;
using CollaborativeSWManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Services
{
    public class FileAttachmentService : IFileAttachmentService
    {
        private const long DefaultMaxUploadBytes = 10 * 1024 * 1024;

        private readonly ApplicationDbContext _dbContext;
        private readonly IMessageService _messageService;
        private readonly IWebHostEnvironment _environment;

        public FileAttachmentService(
            ApplicationDbContext dbContext,
            IMessageService messageService,
            IWebHostEnvironment environment)
        {
            _dbContext = dbContext;
            _messageService = messageService;
            _environment = environment;
        }

        public long MaxUploadBytes => DefaultMaxUploadBytes;

        public async Task<MessageActionResult> UploadAsync(
            IFormFile uploadedFile,
            int workspaceId,
            int channelId,
            int uploaderUserId)
        {
            if (uploadedFile is null || uploadedFile.Length == 0)
            {
                return MessageActionResult.Fail(channelId, "Please select a file to upload.");
            }

            if (uploadedFile.Length > MaxUploadBytes)
            {
                return MessageActionResult.Fail(channelId, "File upload limit is 10 MB.");
            }

            var channelExistsInWorkspace = _dbContext.Channels
                .AsNoTracking()
                .Any(channel =>
                    channel.Id == channelId &&
                    channel.WorkspaceId == workspaceId);

            if (!channelExistsInWorkspace)
            {
                return MessageActionResult.Fail(channelId, "File could not be uploaded because the channel is not available in the selected workspace.");
            }

            var uploaderIsWorkspaceMember = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Any(membership =>
                    membership.UserId == uploaderUserId &&
                    membership.WorkspaceId == workspaceId);

            if (!uploaderIsWorkspaceMember)
            {
                return MessageActionResult.Fail(channelId, "You do not have access to upload files in this workspace.");
            }

            var safeOriginalFileName = Path.GetFileName(uploadedFile.FileName ?? string.Empty);

            if (string.IsNullOrWhiteSpace(safeOriginalFileName))
            {
                return MessageActionResult.Fail(channelId, "Uploaded file name is invalid.");
            }

            var storedFileName = $"{Guid.NewGuid():N}{Path.GetExtension(safeOriginalFileName)}";
            var relativeStoragePath = Path.Combine("attachments", workspaceId.ToString(), channelId.ToString());
            var storageRoot = GetStorageRoot();
            var targetDirectory = Path.Combine(storageRoot, relativeStoragePath);

            Directory.CreateDirectory(targetDirectory);

            var physicalPath = Path.Combine(targetDirectory, storedFileName);

            await using (var fileStream = new FileStream(physicalPath, FileMode.CreateNew))
            {
                await uploadedFile.CopyToAsync(fileStream);
            }

            var messageId = _messageService.AddAttachmentMessage(
                workspaceId,
                channelId,
                uploaderUserId,
                safeOriginalFileName);

            if (messageId <= 0)
            {
                TryDeletePhysicalFile(physicalPath);
                return MessageActionResult.Fail(channelId, "File could not be linked to the channel feed.");
            }

            var attachment = new FileAttachment
            {
                WorkspaceId = workspaceId,
                ChannelId = channelId,
                MessageId = messageId,
                UploaderId = uploaderUserId,
                OriginalFileName = safeOriginalFileName,
                StoredFileName = storedFileName,
                RelativeStoragePath = relativeStoragePath,
                FileSizeBytes = uploadedFile.Length,
                ContentType = string.IsNullOrWhiteSpace(uploadedFile.ContentType)
                    ? "application/octet-stream"
                    : uploadedFile.ContentType,
                UploadedAt = DateTimeOffset.UtcNow,
                IsDeleted = false
            };

            _dbContext.FileAttachments.Add(attachment);
            _dbContext.SaveChanges();

            return MessageActionResult.Ok(channelId, "File uploaded successfully.");
        }

        public FileAttachmentOpenResult GetOpenResult(
            int attachmentId,
            int workspaceId,
            int actingUserId)
        {
            var attachment = _dbContext.FileAttachments
                .AsNoTracking()
                .FirstOrDefault(file =>
                    file.Id == attachmentId &&
                    file.WorkspaceId == workspaceId &&
                    !file.IsDeleted);

            if (attachment is null)
            {
                return new FileAttachmentOpenResult
                {
                    Success = false,
                    Message = "File attachment was not found."
                };
            }

            var userCanAccessWorkspace = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Any(membership =>
                    membership.UserId == actingUserId &&
                    membership.WorkspaceId == workspaceId);

            if (!userCanAccessWorkspace)
            {
                return new FileAttachmentOpenResult
                {
                    Success = false,
                    ChannelId = attachment.ChannelId,
                    Message = "You do not have access to this file."
                };
            }

            var physicalPath = BuildPhysicalPath(attachment.RelativeStoragePath, attachment.StoredFileName);

            if (!System.IO.File.Exists(physicalPath))
            {
                return new FileAttachmentOpenResult
                {
                    Success = false,
                    ChannelId = attachment.ChannelId,
                    Message = "The uploaded file is missing from storage."
                };
            }

            return new FileAttachmentOpenResult
            {
                Success = true,
                ChannelId = attachment.ChannelId,
                PhysicalPath = physicalPath,
                ContentType = attachment.ContentType,
                DownloadFileName = attachment.OriginalFileName
            };
        }

        public MessageActionResult DeleteAttachment(
            int attachmentId,
            int workspaceId,
            int actingUserId)
        {
            var attachment = _dbContext.FileAttachments
                .Include(file => file.Message)
                .FirstOrDefault(file =>
                    file.Id == attachmentId &&
                    file.WorkspaceId == workspaceId &&
                    !file.IsDeleted);

            if (attachment is null)
            {
                return MessageActionResult.Fail(null, "File attachment was not found.");
            }

            var actingWorkspaceRole = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Where(membership =>
                    membership.UserId == actingUserId &&
                    membership.WorkspaceId == workspaceId)
                .Select(membership => (WorkspaceRole?)membership.Role)
                .FirstOrDefault();

            var isUploader = attachment.UploaderId == actingUserId;
            var canModerate = actingWorkspaceRole is WorkspaceRole.Owner or WorkspaceRole.Admin;

            if (!isUploader && !canModerate)
            {
                return MessageActionResult.Fail(attachment.ChannelId, "You do not have permission to delete this file.");
            }

            var physicalPath = BuildPhysicalPath(attachment.RelativeStoragePath, attachment.StoredFileName);

            TryDeletePhysicalFile(physicalPath);

            attachment.IsDeleted = true;
            attachment.DeletedAt = DateTimeOffset.UtcNow;

            if (attachment.Message is not null)
            {
                attachment.Message.IsDeleted = true;
                attachment.Message.DeletedAt = DateTime.UtcNow;
            }

            _dbContext.SaveChanges();

            return MessageActionResult.Ok(attachment.ChannelId, "File attachment was deleted.");
        }

        private string GetStorageRoot()
        {
            var repositoryLocalFolder = Path.GetFullPath(
                Path.Combine(_environment.ContentRootPath, "..", ".local", "uploads"));

            Directory.CreateDirectory(repositoryLocalFolder);

            return repositoryLocalFolder;
        }

        private string BuildPhysicalPath(string relativeStoragePath, string storedFileName)
        {
            var storageRoot = GetStorageRoot();

            var combinedPath = Path.GetFullPath(
                Path.Combine(storageRoot, relativeStoragePath, storedFileName));

            if (!combinedPath.StartsWith(storageRoot, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Invalid attachment storage path.");
            }

            return combinedPath;
        }

        private static void TryDeletePhysicalFile(string physicalPath)
        {
            try
            {
                if (System.IO.File.Exists(physicalPath))
                {
                    System.IO.File.Delete(physicalPath);
                }
            }
            catch
            {
                // File cleanup should not crash the application.
            }
        }
    }
}