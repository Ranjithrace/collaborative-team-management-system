using System;
using System.Collections.Generic;
using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public class WorkspaceService : IWorkspaceService
    {
        public Workspace GetDefaultWorkspace()
        {
            var baseDate = DateTimeOffset.Now.Date.AddHours(9);

            return new Workspace
            {
                Id = 1,
                Name = "Default Workspace",
                Channels = new List<Channel>
                {
                    new Channel
                    {
                        Id = 1,
                        Name = "general",
                        Messages = new List<Message>
                        {
                            new Message
                            {
                                Id = 1,
                                Author = "Alice",
                                Content = "Welcome to the general channel.",
                                CreatedAt = baseDate.AddMinutes(5)
                            },
                            new Message
                            {
                                Id = 2,
                                Author = "Mark",
                                Content = "Sprint 1 is focused on basic messaging only.",
                                CreatedAt = baseDate.AddMinutes(12)
                            }
                        }
                    },
                    new Channel
                    {
                        Id = 2,
                        Name = "development",
                        Messages = new List<Message>
                        {
                            new Message
                            {
                                Id = 3,
                                Author = "David",
                                Content = "The project skeleton is set up.",
                                CreatedAt = baseDate.AddMinutes(8)
                            },
                            new Message
                            {
                                Id = 4,
                                Author = "Emma",
                                Content = "Next step is displaying messages per selected channel.",
                                CreatedAt = baseDate.AddMinutes(18)
                            }
                        }
                    }
                }
            };
        }
    }
}