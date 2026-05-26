using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using DbMessage = CollaborativeSWManagementSystem.Data.Entities.Message;
using UiMessage = CollaborativeSWManagementSystem.Models.Message;

namespace CollaborativeSWManagementSystem.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext _dbContext;

        public MessageService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public PagedMessagesResult GetLatestMessages(int workspaceId, int channelId, int take)
        {
            var messages = GetChannelMessages(workspaceId, channelId);

            var startIndex = Math.Max(0, messages.Count - take);
            var latestMessages = messages
                .Skip(startIndex)
                .Take(take)
                .ToList();

            return new PagedMessagesResult
            {
                Messages = latestMessages,
                LoadedCount = latestMessages.Count,
                HasOlderMessages = messages.Count > latestMessages.Count
            };
        }

        public PagedMessagesResult GetOlderMessages(int workspaceId, int channelId, int loadedCount, int take)
        {
            var messages = GetChannelMessages(workspaceId, channelId);

            var remainingOlderCount = Math.Max(0, messages.Count - loadedCount);
            var countToLoad = Math.Min(take, remainingOlderCount);
            var startIndex = Math.Max(0, messages.Count - loadedCount - countToLoad);

            var olderMessages = messages
                .Skip(startIndex)
                .Take(countToLoad)
                .ToList();

            var newLoadedCount = loadedCount + olderMessages.Count;

            return new PagedMessagesResult
            {
                Messages = olderMessages,
                LoadedCount = newLoadedCount,
                HasOlderMessages = messages.Count > newLoadedCount
            };
        }

        public bool AddMessage(int workspaceId, int channelId, string text, string authorUsername)
        {
            if (workspaceId <= 0)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(authorUsername))
            {
                return false;
            }

            var channelExistsInWorkspace = _dbContext.Channels
                .AsNoTracking()
                .Any(channel =>
                    channel.Id == channelId &&
                    channel.WorkspaceId == workspaceId);

            if (!channelExistsInWorkspace)
            {
                return false;
            }

            var normalizedAuthorUsername = authorUsername.Trim();

            var author = _dbContext.Users
                .AsNoTracking()
                .Where(user => EF.Functions.Collate(user.Username, "NOCASE") == normalizedAuthorUsername)
                .FirstOrDefault();

            if (author is null)
            {
                return false;
            }

            var message = new DbMessage
            {
                WorkspaceId = workspaceId,
                ChannelId = channelId,
                AuthorId = author.Id,
                Content = text,
                CreatedAt = DateTimeOffset.UtcNow,
                IsDeleted = false
            };

            _dbContext.Messages.Add(message);
            _dbContext.SaveChanges();

            return true;
        }

        public MessageActionResult EditMessage(
            int workspaceId,
            int channelId,
            int messageId,
            int actingUserId,
            string content)
        {
            if (workspaceId <= 0 || channelId <= 0 || messageId <= 0 || actingUserId <= 0)
            {
                return MessageActionResult.Fail(channelId, "Message could not be edited.");
            }

            var trimmedContent = content?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(trimmedContent))
            {
                return MessageActionResult.Fail(channelId, "Edited message content is required.");
            }

            if (trimmedContent.Length > MessageConstraints.MaxMessageLength)
            {
                return MessageActionResult.Fail(
                    channelId,
                    $"Message cannot exceed {MessageConstraints.MaxMessageLength} characters.");
            }

            if (!ChannelBelongsToWorkspace(workspaceId, channelId))
            {
                return MessageActionResult.Fail(
                    channelId,
                    "Message was not found in the selected workspace/channel.");
            }

            var actingWorkspaceRole = GetActingWorkspaceRole(workspaceId, actingUserId);

            if (actingWorkspaceRole is null)
            {
                return MessageActionResult.Fail(
                    channelId,
                    "You do not have access to this workspace.");
            }

            var messageEntity = _dbContext.Messages
                .FirstOrDefault(message =>
                    message.Id == messageId &&
                    message.WorkspaceId == workspaceId &&
                    message.ChannelId == channelId &&
                    message.Channel.WorkspaceId == workspaceId &&
                    !message.IsDeleted);

            if (messageEntity is null)
            {
                return MessageActionResult.Fail(
                    channelId,
                    "Message was not found in the selected workspace/channel.");
            }

            if (messageEntity.AuthorId != actingUserId)
            {
                return MessageActionResult.Fail(
                    channelId,
                    "You can only edit your own messages.");
            }

            messageEntity.Content = trimmedContent;
            messageEntity.EditedAt = DateTime.UtcNow;

            _dbContext.SaveChanges();

            return MessageActionResult.Ok(channelId, "Message was updated.");
        }

        public MessageActionResult DeleteMessage(
            int workspaceId,
            int channelId,
            int messageId,
            int actingUserId)
        {
            if (workspaceId <= 0 || channelId <= 0 || messageId <= 0 || actingUserId <= 0)
            {
                return MessageActionResult.Fail(channelId, "Message could not be deleted.");
            }

            if (!ChannelBelongsToWorkspace(workspaceId, channelId))
            {
                return MessageActionResult.Fail(
                    channelId,
                    "Message was not found in the selected workspace/channel.");
            }

            var hasActiveAttachments = _dbContext.FileAttachments
                .AsNoTracking()
                .Any(attachment =>
                    attachment.MessageId == messageId &&
                    !attachment.IsDeleted);

            if (hasActiveAttachments)
            {
                return MessageActionResult.Fail(
                    channelId,
                    "Use the file delete action to delete uploaded file messages.");
            }

            var actingWorkspaceRole = GetActingWorkspaceRole(workspaceId, actingUserId);

            if (actingWorkspaceRole is null)
            {
                return MessageActionResult.Fail(
                    channelId,
                    "You do not have access to this workspace.");
            }

            var messageEntity = _dbContext.Messages
                .FirstOrDefault(message =>
                    message.Id == messageId &&
                    message.WorkspaceId == workspaceId &&
                    message.ChannelId == channelId &&
                    message.Channel.WorkspaceId == workspaceId &&
                    !message.IsDeleted);

            if (messageEntity is null)
            {
                return MessageActionResult.Fail(
                    channelId,
                    "Message was not found in the selected workspace/channel.");
            }

            var isAuthor = messageEntity.AuthorId == actingUserId;
            var canModerateMessages = actingWorkspaceRole is WorkspaceRole.Owner or WorkspaceRole.Admin;

            if (!isAuthor && !canModerateMessages)
            {
                return MessageActionResult.Fail(
                    channelId,
                    "You do not have permission to delete this message.");
            }

            messageEntity.IsDeleted = true;
            messageEntity.DeletedAt = DateTime.UtcNow;

            _dbContext.SaveChanges();

            return MessageActionResult.Ok(channelId, "Message was deleted.");
        }

        private WorkspaceRole? GetActingWorkspaceRole(int workspaceId, int actingUserId)
        {
            return _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Where(membership =>
                    membership.WorkspaceId == workspaceId &&
                    membership.UserId == actingUserId)
                .Select(membership => (WorkspaceRole?)membership.Role)
                .FirstOrDefault();
        }

        private bool ChannelBelongsToWorkspace(int workspaceId, int channelId)
        {
            return _dbContext.Channels
                .AsNoTracking()
                .Any(channel =>
                    channel.Id == channelId &&
                    channel.WorkspaceId == workspaceId);
        }

        private List<UiMessage> GetChannelMessages(int workspaceId, int channelId)
        {
            if (workspaceId <= 0 || channelId <= 0)
            {
                return new List<UiMessage>();
            }

            return _dbContext.Messages
                .AsNoTracking()
                .Include(message => message.Author)
                .Include(message => message.Channel)
                .Include(message => message.FileAttachments)
                    .ThenInclude(attachment => attachment.Uploader)
                .Where(message =>
                    message.WorkspaceId == workspaceId &&
                    message.ChannelId == channelId &&
                    message.Channel.WorkspaceId == workspaceId &&
                    !message.IsDeleted)
                .ToList()
                .OrderBy(message => message.CreatedAt)
                .ThenBy(message => message.Id)
                .Select(message =>
                {
                    var authorMembership = _dbContext.WorkspaceMemberships
                        .AsNoTracking()
                        .Include(membership => membership.CustomDisplayRole)
                        .FirstOrDefault(membership =>
                            membership.UserId == message.AuthorId &&
                            membership.WorkspaceId == message.WorkspaceId);

                    var customDisplayRole = authorMembership?.CustomDisplayRole;

                    return new UiMessage
                    {
                        Id = message.Id,
                        WorkspaceId = message.WorkspaceId,
                        ChannelId = message.ChannelId,
                        AuthorUserId = message.AuthorId,
                        Author = message.Author.Username,
                        Rank = MapAuthorRank(authorMembership?.Role),
                        CustomDisplayRoleName = customDisplayRole?.Name ?? string.Empty,
                        CustomDisplayRoleColorHex = customDisplayRole?.ColorHex ?? string.Empty,
                        CustomDisplayRoleTextColor = customDisplayRole is null
                            ? string.Empty
                            : CustomDisplayRoleRules.GetReadableTextColor(customDisplayRole.ColorHex),
                        Content = message.Content,
                        CreatedAt = message.CreatedAt,
                        EditedAt = message.EditedAt,
                        Attachments = message.FileAttachments
                            .Where(attachment => !attachment.IsDeleted)
                            .OrderBy(attachment => attachment.UploadedAt)
                            .Select(attachment => new FileAttachmentViewModel
                            {
                                Id = attachment.Id,
                                OriginalFileName = attachment.OriginalFileName,
                                FileSizeBytes = attachment.FileSizeBytes,
                                ContentType = attachment.ContentType,
                                UploadedBy = attachment.Uploader.Username,
                                UploadedAt = attachment.UploadedAt
                            })
                            .ToList()
                    };
                })
                .ToList();
        }

        private static AuthorRank MapAuthorRank(WorkspaceRole? workspaceRole)
        {
            return workspaceRole switch
            {
                WorkspaceRole.Owner => AuthorRank.Owner,
                WorkspaceRole.Admin => AuthorRank.Admin,
                WorkspaceRole.Coder => AuthorRank.Coder,
                WorkspaceRole.Member => AuthorRank.Member,
                _ => AuthorRank.User
            };
        }

        public int AddAttachmentMessage(int workspaceId, int channelId, int authorUserId, string originalFileName)
        {
            if (workspaceId <= 0 || channelId <= 0 || authorUserId <= 0)
            {
                return 0;
            }

            var channelExistsInWorkspace = _dbContext.Channels
                .AsNoTracking()
                .Any(channel =>
                    channel.Id == channelId &&
                    channel.WorkspaceId == workspaceId);

            if (!channelExistsInWorkspace)
            {
                return 0;
            }

            var authorExists = _dbContext.Users
                .AsNoTracking()
                .Any(user => user.Id == authorUserId);

            if (!authorExists)
            {
                return 0;
            }

            var message = new DbMessage
            {
                WorkspaceId = workspaceId,
                ChannelId = channelId,
                AuthorId = authorUserId,
                Content = $"Uploaded file: {originalFileName}",
                CreatedAt = DateTimeOffset.UtcNow,
                IsDeleted = false
            };

            _dbContext.Messages.Add(message);
            _dbContext.SaveChanges();

            return message.Id;
        }
    }
}
