using System;
using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using DbChannel = CollaborativeSWManagementSystem.Data.Entities.Channel;
using DbMessage = CollaborativeSWManagementSystem.Data.Entities.Message;
using DbUser = CollaborativeSWManagementSystem.Data.Entities.User;
using DbWorkspace = CollaborativeSWManagementSystem.Data.Entities.Workspace;
using DbWorkspaceMembership = CollaborativeSWManagementSystem.Data.Entities.WorkspaceMembership;

namespace CollaborativeSWManagementSystem.Tests.Integration
{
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