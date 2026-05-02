using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public class RuntimeCollaborationState
    {
        private readonly object _syncRoot = new();
        private readonly List<Channel> _createdChannels = new();
        private readonly Dictionary<int, string> _renamedChannels = new();
        private readonly Dictionary<int, List<Message>> _runtimeMessagesByChannel = new();

        public IReadOnlyList<Channel> GetCreatedChannels()
        {
            lock (_syncRoot)
            {
                return _createdChannels
                    .Select(channel => new Channel
                    {
                        Id = channel.Id,
                        Name = channel.Name
                    })
                    .ToList();
            }
        }

        public IReadOnlyDictionary<int, string> GetRenamedChannels()
        {
            lock (_syncRoot)
            {
                return new Dictionary<int, string>(_renamedChannels);
            }
        }

        public Channel AddChannel(string name, int nextChannelId)
        {
            lock (_syncRoot)
            {
                var newChannel = new Channel
                {
                    Id = nextChannelId,
                    Name = name
                };

                _createdChannels.Add(newChannel);
                _runtimeMessagesByChannel.TryAdd(newChannel.Id, new List<Message>());

                return new Channel
                {
                    Id = newChannel.Id,
                    Name = newChannel.Name
                };
            }
        }

        public Channel RenameChannel(int channelId, string newName)
        {
            lock (_syncRoot)
            {
                var createdChannel = _createdChannels.FirstOrDefault(channel => channel.Id == channelId);

                if (createdChannel is not null)
                {
                    createdChannel.Name = newName;
                }

                _renamedChannels[channelId] = newName;

                return new Channel
                {
                    Id = channelId,
                    Name = newName
                };
            }
        }

        public IReadOnlyList<Message> GetRuntimeMessages(int channelId)
        {
            lock (_syncRoot)
            {
                if (!_runtimeMessagesByChannel.TryGetValue(channelId, out var messages))
                {
                    return new List<Message>();
                }

                return messages
                    .Select(message => new Message
                    {
                        Id = message.Id,
                        ChannelId = message.ChannelId,
                        Author = message.Author,
                        Rank = message.Rank,
                        Content = message.Content,
                        CreatedAt = message.CreatedAt
                    })
                    .ToList();
            }
        }

        public void AddRuntimeMessage(int channelId, string content, int nextMessageId)
        {
            lock (_syncRoot)
            {
                if (!_runtimeMessagesByChannel.TryGetValue(channelId, out var messages))
                {
                    messages = new List<Message>();
                    _runtimeMessagesByChannel[channelId] = messages;
                }

                messages.Add(new Message
                {
                    Id = nextMessageId,
                    ChannelId = channelId,
                    Author = "Default",
                    Rank = AuthorRank.User,
                    Content = content,
                    CreatedAt = DateTimeOffset.Now
                });
            }
        }
    }
}