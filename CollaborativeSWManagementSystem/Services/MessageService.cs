using System;
using System.Collections.Generic;
using System.Linq;
using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public class MessageService : IMessageService
    {
        private readonly Dictionary<int, List<Message>> _messagesByChannel;

        public MessageService()
        {
            var baseTime = new DateTimeOffset(DateTime.Today.AddHours(9), DateTimeOffset.Now.Offset);

            _messagesByChannel = new Dictionary<int, List<Message>>
            {
                [1] = BuildMessagesForChannel(1, baseTime, GetGeneralSeedData()),
                [2] = BuildMessagesForChannel(2, baseTime, GetDevelopmentSeedData()),
                [3] = new List<Message>()
            };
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
            if (!_messagesByChannel.ContainsKey(channelId))
                return;

            var messages = _messagesByChannel[channelId];

            var newId = messages.Any() ? messages.Max(m => m.Id) + 1 : channelId * 1000 + 1;

            messages.Add(new Message
            {
                Id = newId,
                ChannelId = channelId,
                Author = "Default", 
                Rank = AuthorRank.User,
                Content = content,
                CreatedAt = DateTimeOffset.Now
            });
        }

        private List<Message> GetChannelMessages(int channelId)
        {
            if (!_messagesByChannel.TryGetValue(channelId, out var messages))
            {
                messages = new List<Message>();
                _messagesByChannel[channelId] = messages;
            }

            return messages;
        }

        private List<Message> BuildMessagesForChannel(
            int channelId,
            DateTimeOffset startTime,
            List<(string Author, AuthorRank Rank, string Content)> seedData)
        {
            var messages = new List<Message>();

            for (var i = 0; i < seedData.Count; i++)
            {
                var item = seedData[i];

                messages.Add(new Message
                {
                    Id = channelId * 1000 + i + 1,
                    ChannelId = channelId,
                    Author = item.Author,
                    Rank = item.Rank,
                    Content = item.Content,
                    CreatedAt = startTime.AddMinutes(i * 7)
                });
            }

            return messages;
        }

        private List<(string Author, AuthorRank Rank, string Content)> GetGeneralSeedData()
        {
            return new List<(string Author, AuthorRank Rank, string Content)>
            {
                ("Alice", AuthorRank.Admin, "Welcome to the general channel. Please use this space for broad team communication."),
                ("Mark", AuthorRank.User, "Sprint 1 is focused only on seeded workspace, channels, viewing messages, and basic sending."),
                ("Nina", AuthorRank.Coder, "Let’s keep anything related to AI, files, voice, and Trello in the later backlog."),
                ("Alice", AuthorRank.Admin, "Please post team-wide updates here so everyone can stay aligned."),
                ("Olivia", AuthorRank.User, "Daily standups can be summarized here when there is something relevant for the full team."),
                ("Sam", AuthorRank.Coder, "If a discussion becomes highly technical, we should move it into the development channel."),
                ("Mark", AuthorRank.User, "Keeping messages focused will make the MVP easier to test."),
                ("Emma", AuthorRank.User, "Remember that channel names should stay topic-based and easy to understand."),
                ("Alice", AuthorRank.Admin, "We will keep voice, file management, and AI features in the later backlog."),
                ("Nina", AuthorRank.Coder, "UI polish can wait until the basic conversation flow is stable."),
                ("Sam", AuthorRank.Coder, "Switching channels should feel fast even before we add more advanced features."),
                ("Olivia", AuthorRank.User, "Please create Jira tickets with one clear outcome and small scope."),
                ("Alice", AuthorRank.Admin, "The MVP should feel usable the moment the app opens."),
                ("Mark", AuthorRank.User, "If a ticket feels too large, split it before bringing it into Sprint 1."),
                ("Emma", AuthorRank.User, "General planning questions can be kept in this channel."),
                ("Nina", AuthorRank.Coder, "We should seed enough demo data to test scrolling behavior properly."),
                ("Sam", AuthorRank.Coder, "Older messages should not be loaded all at once in larger channels."),
                ("Alice", AuthorRank.Admin, "Consistent naming now will make future permissions easier to build."),
                ("Olivia", AuthorRank.User, "Acceptance criteria should stay short, testable, and specific."),
                ("Mark", AuthorRank.User, "A default workspace helps the app feel complete on first launch."),
                ("Nina", AuthorRank.Coder, "Later we can add search once the core conversation flow is solid."),
                ("Emma", AuthorRank.User, "Message timestamps help users understand the order of discussion."),
                ("Alice", AuthorRank.Admin, "Good progress so far. Next step after this is wiring message sending.")
            };
        }

        private List<(string Author, AuthorRank Rank, string Content)> GetDevelopmentSeedData()
        {
            return new List<(string Author, AuthorRank Rank, string Content)>
            {
                ("David", AuthorRank.Coder, "The project skeleton is set up and the default workspace is seeded."),
                ("Emma", AuthorRank.User, "Next steps are channel switching, displaying messages, and message sending."),
                ("Sam", AuthorRank.Coder, "Keep the structure simple so future features can be added without rewriting the UI."),
                ("Lena", AuthorRank.Coder, "The controller should decide which channel is selected before rendering the page."),
                ("Noah", AuthorRank.Coder, "A dedicated message service will scale better than storing all messages in every channel."),
                ("Priya", AuthorRank.Admin, "Please keep the architecture clean even though this is still Sprint 1."),
                ("David", AuthorRank.Coder, "We should only load a small page of recent messages on first render."),
                ("Sam", AuthorRank.Coder, "Loading older messages on scroll is a good bridge toward future infinite scroll."),
                ("Emma", AuthorRank.User, "The view model should carry selected channel information and the current message page."),
                ("Noah", AuthorRank.Coder, "Keeping workspace and message loading separate makes future APIs easier."),
                ("Lena", AuthorRank.Coder, "A channel can stay lightweight with just Id and Name."),
                ("Priya", AuthorRank.Admin, "Role badges are useful because users can quickly see who is an admin or coder."),
                ("David", AuthorRank.Coder, "A timestamp should be displayed in a human-readable format."),
                ("Sam", AuthorRank.Coder, "It is also helpful to keep the ISO timestamp in the time element for semantics."),
                ("Emma", AuthorRank.User, "The page should remain readable on smaller screens too."),
                ("Noah", AuthorRank.Coder, "Later we can move from in-memory seeded data to a real database."),
                ("Lena", AuthorRank.Coder, "When we switch to a database, message paging should become query-based."),
                ("Priya", AuthorRank.Admin, "Channel switching should stay fast even when the message history grows."),
                ("David", AuthorRank.Coder, "We should avoid loading every channel’s full history on a single request."),
                ("Sam", AuthorRank.Coder, "A scroll container with auto-load near the top will work well for this sprint."),
                ("Emma", AuthorRank.User, "Person D will have an easier time once the selected channel already has paged messages."),
                ("Noah", AuthorRank.Coder, "Person B can later add active channel highlighting without changing the message logic."),
                ("Priya", AuthorRank.Admin, "This structure is a good stepping stone toward richer collaboration features later.")
            };
        }
    }
}