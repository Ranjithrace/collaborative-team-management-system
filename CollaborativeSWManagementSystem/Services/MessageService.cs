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

        public PagedMessagesResult GetLatestMessages(int channelId, int take)
        {
            var messages = GetChannelMessages(channelId);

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

        public PagedMessagesResult GetOlderMessages(int channelId, int loadedCount, int take)
        {
            var messages = GetChannelMessages(channelId);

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

        public bool AddMessage(int channelId, string text, string authorUsername)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(authorUsername))
            {
                return false;
            }

            var channelExists = _dbContext.Channels
                .AsNoTracking()
                .Any(channel => channel.Id == channelId);

            if (!channelExists)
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
                ChannelId = channelId,
                AuthorId = author.Id,
                Content = text,
                CreatedAt = DateTimeOffset.UtcNow
            };

            _dbContext.Messages.Add(message);
            _dbContext.SaveChanges();

            return true;
        }

        private List<UiMessage> GetChannelMessages(int channelId)
        {
            return _dbContext.Messages
                .AsNoTracking()
                .Include(message => message.Author)
                .Where(message => message.ChannelId == channelId)
                .ToList()
                .OrderBy(message => message.CreatedAt)
                .ThenBy(message => message.Id)
                .Select(message => new UiMessage
                {
                    Id = message.Id,
                    ChannelId = message.ChannelId,
                    Author = message.Author.Username,
                    Rank = MapAuthorRank(message.Author.Role),
                    Content = message.Content,
                    CreatedAt = message.CreatedAt
                })
                .ToList();
        }

        private static AuthorRank MapAuthorRank(string role)
        {
            if (Enum.TryParse<AuthorRank>(role, ignoreCase: true, out var rank))
            {
                return rank;
            }

            return AuthorRank.User;
        }
    }
}