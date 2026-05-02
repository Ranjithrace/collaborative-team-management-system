using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly RuntimeCollaborationState _runtimeState;

        public MessageService(ApplicationDbContext dbContext, RuntimeCollaborationState runtimeState)
        {
            _dbContext = dbContext;
            _runtimeState = runtimeState;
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

        public void AddMessage(int channelId, string content)
        {
            var channelExists = _dbContext.Channels
                .AsNoTracking()
                .Any(channel => channel.Id == channelId)
                || _runtimeState.GetCreatedChannels().Any(channel => channel.Id == channelId);

            if (!channelExists)
            {
                return;
            }

            var highestPersistedMessageId = _dbContext.Messages
                .AsNoTracking()
                .Select(message => (int?)message.Id)
                .Max() ?? 0;

            var highestRuntimeMessageId = _runtimeState.GetRuntimeMessages(channelId)
                .Select(message => (int?)message.Id)
                .Max() ?? 0;

            var nextMessageId = Math.Max(highestPersistedMessageId, highestRuntimeMessageId) + 1;

            _runtimeState.AddRuntimeMessage(channelId, content, nextMessageId);
        }

        private List<Message> GetChannelMessages(int channelId)
        {
            var persistedMessages = _dbContext.Messages
                .AsNoTracking()
                .Include(message => message.Author)
                .Where(message => message.ChannelId == channelId)
                .ToList()
                .OrderBy(message => message.CreatedAt)
                .ThenBy(message => message.Id)
                .Select(message => new Message
                {
                    Id = message.Id,
                    ChannelId = message.ChannelId,
                    Author = message.Author.Username,
                    Rank = MapAuthorRank(message.Author.Role),
                    Content = message.Content,
                    CreatedAt = message.CreatedAt
                })
                .ToList();

            var runtimeMessages = _runtimeState.GetRuntimeMessages(channelId);

            return persistedMessages
                .Concat(runtimeMessages)
                .OrderBy(message => message.CreatedAt)
                .ThenBy(message => message.Id)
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