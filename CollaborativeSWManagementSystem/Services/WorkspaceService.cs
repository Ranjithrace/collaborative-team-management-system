using System.Collections.Generic;
using System.Linq;
using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public class WorkspaceService : IWorkspaceService
    {
        private readonly Workspace _workspace;

        public WorkspaceService()
        {
            _workspace = new Workspace
            {
                Id = 1,
                Name = "Default Workspace",
                Channels = new List<Channel>
                {
                    new Channel
                    {
                        Id = 1,
                        Name = "general"
                    },
                    new Channel
                    {
                        Id = 2,
                        Name = "development"
                    },
                    new Channel
                    {
                        Id = 3,
                        Name = "empty-channel"
                    }
                }
            };
        }

        public Workspace GetDefaultWorkspace()
        {
            return _workspace;
        }

        public Channel AddChannel(string name)
        {
            var nextChannelId = _workspace.Channels.Any()
                ? _workspace.Channels.Max(channel => channel.Id) + 1
                : 1;

            var newChannel = new Channel
            {
                Id = nextChannelId,
                Name = name
            };

            _workspace.Channels.Add(newChannel);

            return newChannel;
        }
    }
}