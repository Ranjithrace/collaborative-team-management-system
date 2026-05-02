using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Services
{
    public class WorkspaceService : IWorkspaceService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly RuntimeCollaborationState _runtimeState;

        public WorkspaceService(ApplicationDbContext dbContext, RuntimeCollaborationState runtimeState)
        {
            _dbContext = dbContext;
            _runtimeState = runtimeState;
        }

        public Workspace GetDefaultWorkspace()
        {
            var channels = _dbContext.Channels
                .AsNoTracking()
                .OrderBy(channel => channel.Id)
                .Select(channel => new Channel
                {
                    Id = channel.Id,
                    Name = channel.Name
                })
                .ToList();

            var runtimeRenames = _runtimeState.GetRenamedChannels();

            foreach (var channel in channels)
            {
                if (runtimeRenames.TryGetValue(channel.Id, out var runtimeName))
                {
                    channel.Name = runtimeName;
                }
            }

            var runtimeChannels = _runtimeState.GetCreatedChannels();

            foreach (var channel in runtimeChannels)
            {
                if (runtimeRenames.TryGetValue(channel.Id, out var runtimeName))
                {
                    channel.Name = runtimeName;
                }

                if (channels.All(existingChannel => existingChannel.Id != channel.Id))
                {
                    channels.Add(new Channel
                    {
                        Id = channel.Id,
                        Name = channel.Name
                    });
                }
            }

            return new Workspace
            {
                Id = 1,
                Name = "Default Workspace",
                Channels = channels
                    .OrderBy(channel => channel.Id)
                    .ToList()
            };
        }

        public Channel AddChannel(string name)
        {
            var highestPersistedChannelId = _dbContext.Channels
                .AsNoTracking()
                .Select(channel => (int?)channel.Id)
                .Max() ?? 0;

            var highestRuntimeChannelId = _runtimeState.GetCreatedChannels()
                .Select(channel => (int?)channel.Id)
                .Max() ?? 0;

            var nextChannelId = Math.Max(highestPersistedChannelId, highestRuntimeChannelId) + 1;

            return _runtimeState.AddChannel(name, nextChannelId);
        }

        public Channel RenameChannel(int channelId, string newName)
        {
            var channelExists = _dbContext.Channels
                .AsNoTracking()
                .Any(channel => channel.Id == channelId)
                || _runtimeState.GetCreatedChannels().Any(channel => channel.Id == channelId);

            if (!channelExists)
            {
                throw new InvalidOperationException("Channel was not found.");
            }

            return _runtimeState.RenameChannel(channelId, newName);
        }
    }
}