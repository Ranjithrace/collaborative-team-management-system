using System.Collections.Generic;
using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public class WorkspaceService : IWorkspaceService
    {
        public Workspace GetDefaultWorkspace()
        {
            return new Workspace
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
    }
}