using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using ChannelEntity = CollaborativeSWManagementSystem.Data.Entities.Channel;
using WorkspaceEntity = CollaborativeSWManagementSystem.Data.Entities.Workspace;
using WorkspaceMembershipEntity = CollaborativeSWManagementSystem.Data.Entities.WorkspaceMembership;

namespace CollaborativeSWManagementSystem.Services
{
    public class WorkspaceService : IWorkspaceService
    {
        private readonly ApplicationDbContext _dbContext;

        public WorkspaceService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Workspace GetDefaultWorkspace()
        {
            return new Workspace
            {
                Id = 1,
                Name = "Default Workspace",
                Channels = GetCurrentChannels(1)
            };
        }

        public WorkspaceSelectionContext GetWorkspaceSelectionContextForUser(int userId, int? preferredWorkspaceId = null)
        {
            if (userId <= 0)
            {
                return new WorkspaceSelectionContext();
            }

            var memberships = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Include(membership => membership.Workspace)
                .Where(membership => membership.UserId == userId)
                .OrderBy(membership => membership.WorkspaceId)
                .Select(membership => new
                {
                    membership.WorkspaceId,
                    WorkspaceName = membership.Workspace.Name,
                    membership.Role
                })
                .ToList();

            var availableWorkspaces = memberships
                .Select(membership => new Workspace
                {
                    Id = membership.WorkspaceId,
                    Name = membership.WorkspaceName
                })
                .ToList();

            var selectedMembership = preferredWorkspaceId is null
                ? memberships.FirstOrDefault()
                : memberships.FirstOrDefault(membership => membership.WorkspaceId == preferredWorkspaceId.Value)
                    ?? memberships.FirstOrDefault();

            if (selectedMembership is null)
            {
                return new WorkspaceSelectionContext
                {
                    AvailableWorkspaces = availableWorkspaces
                };
            }

            return new WorkspaceSelectionContext
            {
                AvailableWorkspaces = availableWorkspaces,
                SelectedWorkspace = new Workspace
                {
                    Id = selectedMembership.WorkspaceId,
                    Name = selectedMembership.WorkspaceName,
                    Channels = GetCurrentChannels(selectedMembership.WorkspaceId)
                },
                SelectedWorkspaceRole = selectedMembership.Role
            };
        }

        public Workspace CreateWorkspaceForUser(int userId, string workspaceName)
        {
            if (userId <= 0)
            {
                throw new InvalidOperationException("An authenticated user is required to create a workspace.");
            }

            var trimmedWorkspaceName = workspaceName?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(trimmedWorkspaceName))
            {
                throw new InvalidOperationException("Workspace name is required.");
            }

            using var transaction = _dbContext.Database.BeginTransaction();

            try
            {
                var workspaceEntity = new WorkspaceEntity
                {
                    Name = trimmedWorkspaceName
                };

                _dbContext.Workspaces.Add(workspaceEntity);
                _dbContext.SaveChanges();

                var membershipEntity = new WorkspaceMembershipEntity
                {
                    UserId = userId,
                    WorkspaceId = workspaceEntity.Id,
                    Role = WorkspaceRole.Owner
                };

                _dbContext.WorkspaceMemberships.Add(membershipEntity);
                _dbContext.SaveChanges();

                transaction.Commit();

                return new Workspace
                {
                    Id = workspaceEntity.Id,
                    Name = workspaceEntity.Name
                };
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public Channel AddChannel(int workspaceId, string name)
        {
            var workspaceExists = _dbContext.Workspaces
                .AsNoTracking()
                .Any(workspace => workspace.Id == workspaceId);

            if (!workspaceExists)
            {
                throw new InvalidOperationException("Workspace was not found in the database.");
            }

            var channelEntity = new ChannelEntity
            {
                WorkspaceId = workspaceId,
                Name = name
            };

            _dbContext.Channels.Add(channelEntity);
            _dbContext.SaveChanges();

            return new Channel
            {
                Id = channelEntity.Id,
                WorkspaceId = channelEntity.WorkspaceId,
                Name = channelEntity.Name
            };
        }

        public Channel RenameChannel(int workspaceId, int channelId, string newName)
        {
            var channelEntity = _dbContext.Channels
                .FirstOrDefault(channel =>
                    channel.Id == channelId &&
                    channel.WorkspaceId == workspaceId);

            if (channelEntity is null)
            {
                throw new InvalidOperationException("Channel was not found in the selected workspace.");
            }

            channelEntity.Name = newName;
            _dbContext.SaveChanges();

            return new Channel
            {
                Id = channelEntity.Id,
                WorkspaceId = channelEntity.WorkspaceId,
                Name = channelEntity.Name
            };
        }

        private List<Channel> GetCurrentChannels(int workspaceId)
        {
            return _dbContext.Channels
                .AsNoTracking()
                .Where(channel => channel.WorkspaceId == workspaceId)
                .OrderBy(channel => channel.Id)
                .Select(channel => new Channel
                {
                    Id = channel.Id,
                    WorkspaceId = channel.WorkspaceId,
                    Name = channel.Name
                })
                .ToList();
        }

        public Workspace RenameWorkspace(int workspaceId, string newName)
        {
            var trimmedWorkspaceName = newName?.Trim() ?? string.Empty;

            if (workspaceId <= 0)
            {
                throw new InvalidOperationException("A valid workspace is required.");
            }

            if (string.IsNullOrWhiteSpace(trimmedWorkspaceName))
            {
                throw new InvalidOperationException("Workspace name is required.");
            }

            var workspaceEntity = _dbContext.Workspaces
                .FirstOrDefault(workspace => workspace.Id == workspaceId);

            if (workspaceEntity is null)
            {
                throw new InvalidOperationException("Workspace was not found.");
            }

            workspaceEntity.Name = trimmedWorkspaceName;

            _dbContext.SaveChanges();

            return new Workspace
            {
                Id = workspaceEntity.Id,
                Name = workspaceEntity.Name,
                Channels = GetCurrentChannels(workspaceEntity.Id)
            };
        }

        public void DeleteWorkspace(int workspaceId)
        {
            if (workspaceId <= 0)
            {
                throw new InvalidOperationException("A valid workspace is required.");
            }

            var workspaceEntity = _dbContext.Workspaces
                .FirstOrDefault(workspace => workspace.Id == workspaceId);

            if (workspaceEntity is null)
            {
                throw new InvalidOperationException("Workspace was not found.");
            }

            _dbContext.Workspaces.Remove(workspaceEntity);
            _dbContext.SaveChanges();
        }
    }
}