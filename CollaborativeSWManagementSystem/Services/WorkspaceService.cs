using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using ChannelEntity = CollaborativeSWManagementSystem.Data.Entities.Channel;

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
            var channelEntity = new ChannelEntity
            {
                Name = name
            };

            _dbContext.Channels.Add(channelEntity);
            _dbContext.SaveChanges();

            return new Channel
            {
                Id = channelEntity.Id,
                Name = channelEntity.Name
            };
        }

        public Channel RenameChannel(int channelId, string newName)
        {
            var channelEntity = _dbContext.Channels
                .FirstOrDefault(channel => channel.Id == channelId);

            if (channelEntity is null)
            {
                throw new InvalidOperationException("Channel was not found in the database.");
            }

            channelEntity.Name = newName;
            _dbContext.SaveChanges();

            return new Channel
            {
                Id = channelEntity.Id,
                Name = channelEntity.Name
            };
        }
    }
}