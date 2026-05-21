using System;
using System.Linq;
using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;
using DbChannel = CollaborativeSWManagementSystem.Data.Entities.Channel;
using DbMessage = CollaborativeSWManagementSystem.Data.Entities.Message;
using DbUser = CollaborativeSWManagementSystem.Data.Entities.User;
using DbWorkspace = CollaborativeSWManagementSystem.Data.Entities.Workspace;
using DbWorkspaceAccessRequest = CollaborativeSWManagementSystem.Data.Entities.WorkspaceAccessRequest;
using DbWorkspaceMembership = CollaborativeSWManagementSystem.Data.Entities.WorkspaceMembership;

namespace CollaborativeSWManagementSystem.Tests.Integration
{
    public class DatabaseBackedIntegrationTests
    {
        [Fact]
        public void SeededDemoStyleUsers_CanBeLoadedWithExpectedUsernamesAndRoles()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();

            var users = dbContext.Users
                .AsNoTracking()
                .OrderBy(user => user.Id)
                .ToList();

            Assert.Contains(users, user => user.Username == "admin" && user.Role == "Admin");
            Assert.Contains(users, user => user.Username == "member" && user.Role == "Member");
            Assert.Contains(users, user => user.Username == "workspace-owner" && user.Role == "Member");
            Assert.Contains(users, user => user.Username == "workspace-admin" && user.Role == "Member");
            Assert.Contains(users, user => user.Username == "workspace-coder" && user.Role == "Member");
            Assert.Contains(users, user => user.Username == "workspace-member" && user.Role == "Member");
        }

        [Fact]
        public void WorkspaceMembership_PersistsWorkspaceSpecificRole()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();

            var ownerMembership = dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Single(membership =>
                    membership.UserId == IntegrationTestDatabase.WorkspaceOwnerUserId &&
                    membership.WorkspaceId == IntegrationTestDatabase.DefaultWorkspaceId);

            Assert.Equal(WorkspaceRole.Owner, ownerMembership.Role);
        }

        [Fact]
        public void WorkspaceService_ResolvesSelectedWorkspaceRole_FromMembershipInsteadOfGlobalRole()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();

            var workspaceService = new WorkspaceService(dbContext);

            var globalUserRole = dbContext.Users
                .AsNoTracking()
                .Where(user => user.Id == IntegrationTestDatabase.WorkspaceOwnerUserId)
                .Select(user => user.Role)
                .Single();

            var workspaceSelection = workspaceService.GetWorkspaceSelectionContextForUser(
                IntegrationTestDatabase.WorkspaceOwnerUserId,
                IntegrationTestDatabase.DefaultWorkspaceId);

            Assert.Equal("Member", globalUserRole);
            Assert.Equal(WorkspaceRole.Owner, workspaceSelection.SelectedWorkspaceRole);
            Assert.Equal(IntegrationTestDatabase.DefaultWorkspaceId, workspaceSelection.SelectedWorkspace?.Id);
        }

        [Fact]
        public void WorkspaceAccessRequest_CanBeStoredWithPendingStatus()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();

            var accessRequest = new DbWorkspaceAccessRequest
            {
                UserId = IntegrationTestDatabase.WorkspaceMemberUserId,
                WorkspaceId = IntegrationTestDatabase.RequestableWorkspaceId,
                Status = WorkspaceAccessRequestStatus.Pending,
                RequestedAt = DateTimeOffset.UtcNow
            };

            dbContext.WorkspaceAccessRequests.Add(accessRequest);
            dbContext.SaveChanges();

            var storedRequest = dbContext.WorkspaceAccessRequests
                .AsNoTracking()
                .Single(request => request.Id == accessRequest.Id);

            Assert.Equal(IntegrationTestDatabase.WorkspaceMemberUserId, storedRequest.UserId);
            Assert.Equal(IntegrationTestDatabase.RequestableWorkspaceId, storedRequest.WorkspaceId);
            Assert.Equal(WorkspaceAccessRequestStatus.Pending, storedRequest.Status);
        }

        [Fact]
        public void DuplicatePendingWorkspaceAccessRequest_IsDetectable()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();

            dbContext.WorkspaceAccessRequests.Add(new DbWorkspaceAccessRequest
            {
                UserId = IntegrationTestDatabase.WorkspaceMemberUserId,
                WorkspaceId = IntegrationTestDatabase.RequestableWorkspaceId,
                Status = WorkspaceAccessRequestStatus.Pending,
                RequestedAt = DateTimeOffset.UtcNow
            });

            dbContext.SaveChanges();

            var pendingRequestAlreadyExists = dbContext.WorkspaceAccessRequests
                .AsNoTracking()
                .Any(request =>
                    request.UserId == IntegrationTestDatabase.WorkspaceMemberUserId &&
                    request.WorkspaceId == IntegrationTestDatabase.RequestableWorkspaceId &&
                    request.Status == WorkspaceAccessRequestStatus.Pending);

            Assert.True(pendingRequestAlreadyExists);

            var pendingRequestCount = dbContext.WorkspaceAccessRequests
                .AsNoTracking()
                .Count(request =>
                    request.UserId == IntegrationTestDatabase.WorkspaceMemberUserId &&
                    request.WorkspaceId == IntegrationTestDatabase.RequestableWorkspaceId &&
                    request.Status == WorkspaceAccessRequestStatus.Pending);

            Assert.Equal(1, pendingRequestCount);
        }

        [Fact]
        public void AdminCreatedUserPersistence_CreatesUserAndSelectedWorkspaceMembership()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();

            var createdUser = new DbUser
            {
                Username = "integration-created-user",
                PasswordHash = "test-password-hash",
                Role = "Member"
            };

            dbContext.Users.Add(createdUser);
            dbContext.SaveChanges();

            dbContext.WorkspaceMemberships.Add(new DbWorkspaceMembership
            {
                UserId = createdUser.Id,
                WorkspaceId = IntegrationTestDatabase.DefaultWorkspaceId,
                Role = WorkspaceRole.Coder
            });

            dbContext.SaveChanges();

            var membership = dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Include(workspaceMembership => workspaceMembership.User)
                .Single(workspaceMembership =>
                    workspaceMembership.UserId == createdUser.Id &&
                    workspaceMembership.WorkspaceId == IntegrationTestDatabase.DefaultWorkspaceId);

            Assert.Equal("integration-created-user", membership.User.Username);
            Assert.Equal(WorkspaceRole.Coder, membership.Role);
        }

        [Fact]
        public void WorkspaceService_LoadsOnlyChannelsForSelectedWorkspace()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();

            var workspaceService = new WorkspaceService(dbContext);

            var defaultWorkspaceContext = workspaceService.GetWorkspaceSelectionContextForUser(
                IntegrationTestDatabase.WorkspaceMemberUserId,
                IntegrationTestDatabase.DefaultWorkspaceId);

            Assert.NotNull(defaultWorkspaceContext.SelectedWorkspace);
            Assert.Contains(defaultWorkspaceContext.SelectedWorkspace!.Channels, channel => channel.Name == "general");
            Assert.DoesNotContain(defaultWorkspaceContext.SelectedWorkspace.Channels, channel => channel.Name == "private-workspace-channel");
        }

        [Fact]
        public void MessageService_PersistsAndLoadsMessagesOnlyForMatchingWorkspaceAndChannel()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();

            var messageService = new MessageService(dbContext);

            var messageWasSaved = messageService.AddMessage(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                "Integration test message",
                "member");

            Assert.True(messageWasSaved);

            var defaultWorkspaceMessages = messageService.GetLatestMessages(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                20);

            var otherWorkspaceMessages = messageService.GetLatestMessages(
                IntegrationTestDatabase.RequestableWorkspaceId,
                IntegrationTestDatabase.RequestableWorkspaceChannelId,
                20);

            Assert.Contains(defaultWorkspaceMessages.Messages, message => message.Content == "Integration test message");
            Assert.DoesNotContain(otherWorkspaceMessages.Messages, message => message.Content == "Integration test message");
        }
    }

    internal sealed class IntegrationTestDatabase : IDisposable
    {
        public const int AdminUserId = 1;
        public const int MemberUserId = 2;
        public const int WorkspaceOwnerUserId = 3;
        public const int WorkspaceAdminUserId = 4;
        public const int WorkspaceCoderUserId = 5;
        public const int WorkspaceMemberUserId = 6;

        public const int DefaultWorkspaceId = 1;
        public const int RequestableWorkspaceId = 2;

        public const int DefaultWorkspaceGeneralChannelId = 1;
        public const int RequestableWorkspaceChannelId = 2;

        private readonly SqliteConnection _connection;

        public IntegrationTestDatabase()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            using var dbContext = CreateContext();
            dbContext.Database.EnsureCreated();
            Seed(dbContext);
        }

        public ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .EnableSensitiveDataLogging()
                .Options;

            return new ApplicationDbContext(options);
        }

        public void Dispose()
        {
            _connection.Dispose();
        }

        private static void Seed(ApplicationDbContext dbContext)
        {
            dbContext.Users.AddRange(
                new DbUser
                {
                    Id = AdminUserId,
                    Username = "admin",
                    PasswordHash = "integration-test-hash",
                    Role = "Admin"
                },
                new DbUser
                {
                    Id = MemberUserId,
                    Username = "member",
                    PasswordHash = "integration-test-hash",
                    Role = "Member"
                },
                new DbUser
                {
                    Id = WorkspaceOwnerUserId,
                    Username = "workspace-owner",
                    PasswordHash = "integration-test-hash",
                    Role = "Member"
                },
                new DbUser
                {
                    Id = WorkspaceAdminUserId,
                    Username = "workspace-admin",
                    PasswordHash = "integration-test-hash",
                    Role = "Member"
                },
                new DbUser
                {
                    Id = WorkspaceCoderUserId,
                    Username = "workspace-coder",
                    PasswordHash = "integration-test-hash",
                    Role = "Member"
                },
                new DbUser
                {
                    Id = WorkspaceMemberUserId,
                    Username = "workspace-member",
                    PasswordHash = "integration-test-hash",
                    Role = "Member"
                });

            dbContext.Workspaces.AddRange(
                new DbWorkspace
                {
                    Id = DefaultWorkspaceId,
                    Name = "Default Workspace"
                },
                new DbWorkspace
                {
                    Id = RequestableWorkspaceId,
                    Name = "Requestable Workspace"
                });

            dbContext.WorkspaceMemberships.AddRange(
                new DbWorkspaceMembership
                {
                    Id = 1,
                    UserId = AdminUserId,
                    WorkspaceId = DefaultWorkspaceId,
                    Role = WorkspaceRole.Owner
                },
                new DbWorkspaceMembership
                {
                    Id = 2,
                    UserId = MemberUserId,
                    WorkspaceId = DefaultWorkspaceId,
                    Role = WorkspaceRole.Member
                },
                new DbWorkspaceMembership
                {
                    Id = 3,
                    UserId = WorkspaceOwnerUserId,
                    WorkspaceId = DefaultWorkspaceId,
                    Role = WorkspaceRole.Owner
                },
                new DbWorkspaceMembership
                {
                    Id = 4,
                    UserId = WorkspaceAdminUserId,
                    WorkspaceId = DefaultWorkspaceId,
                    Role = WorkspaceRole.Admin
                },
                new DbWorkspaceMembership
                {
                    Id = 5,
                    UserId = WorkspaceCoderUserId,
                    WorkspaceId = DefaultWorkspaceId,
                    Role = WorkspaceRole.Coder
                },
                new DbWorkspaceMembership
                {
                    Id = 6,
                    UserId = WorkspaceMemberUserId,
                    WorkspaceId = DefaultWorkspaceId,
                    Role = WorkspaceRole.Member
                });

            dbContext.Channels.AddRange(
                new DbChannel
                {
                    Id = DefaultWorkspaceGeneralChannelId,
                    WorkspaceId = DefaultWorkspaceId,
                    Name = "general"
                },
                new DbChannel
                {
                    Id = RequestableWorkspaceChannelId,
                    WorkspaceId = RequestableWorkspaceId,
                    Name = "private-workspace-channel"
                });

            dbContext.Messages.AddRange(
                new DbMessage
                {
                    Id = 1,
                    WorkspaceId = DefaultWorkspaceId,
                    ChannelId = DefaultWorkspaceGeneralChannelId,
                    AuthorId = MemberUserId,
                    Content = "Default workspace seeded message",
                    CreatedAt = DateTime.UtcNow
                },
                new DbMessage
                {
                    Id = 2,
                    WorkspaceId = RequestableWorkspaceId,
                    ChannelId = RequestableWorkspaceChannelId,
                    AuthorId = AdminUserId,
                    Content = "Other workspace seeded message",
                    CreatedAt = DateTime.UtcNow
                });

            dbContext.SaveChanges();
        }
    }
}