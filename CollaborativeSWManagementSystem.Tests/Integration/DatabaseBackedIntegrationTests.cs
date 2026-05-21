using System;
using System.Linq;
using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
using DbUser = CollaborativeSWManagementSystem.Data.Entities.User;
using DbWorkspaceAccessRequest = CollaborativeSWManagementSystem.Data.Entities.WorkspaceAccessRequest;
using DbWorkspaceMembership = CollaborativeSWManagementSystem.Data.Entities.WorkspaceMembership;

namespace CollaborativeSWManagementSystem.Tests.Integration
{
    [Trait("Jira", "CSMS-153")]
    [Trait("Area", "DatabaseBackedIntegration")]
    public class DatabaseBackedIntegrationTests
    {
        [Fact]
        [Trait("Jira", "CSMS-119")]
        [Trait("Area", "Users")]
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
        [Trait("Jira", "CSMS-109")]
        [Trait("Jira", "CSMS-119")]
        [Trait("Area", "WorkspaceMemberships")]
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
        [Trait("Jira", "CSMS-121")]
        [Trait("Jira", "CSMS-124")]
        [Trait("Area", "SelectedWorkspaceRoles")]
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
        [Trait("Jira", "CSMS-113")]
        [Trait("Area", "WorkspaceAccessRequests")]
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
        [Trait("Jira", "CSMS-113")]
        [Trait("Area", "WorkspaceAccessRequests")]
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

            var activeOrPendingRequestExists = dbContext.WorkspaceAccessRequests
                .AsNoTracking()
                .Any(request =>
                    request.UserId == IntegrationTestDatabase.WorkspaceMemberUserId &&
                    request.WorkspaceId == IntegrationTestDatabase.RequestableWorkspaceId &&
                    request.Status != WorkspaceAccessRequestStatus.Rejected);

            Assert.True(activeOrPendingRequestExists);

            var activeOrPendingRequestCount = dbContext.WorkspaceAccessRequests
                .AsNoTracking()
                .Count(request =>
                    request.UserId == IntegrationTestDatabase.WorkspaceMemberUserId &&
                    request.WorkspaceId == IntegrationTestDatabase.RequestableWorkspaceId &&
                    request.Status != WorkspaceAccessRequestStatus.Rejected);

            Assert.Equal(1, activeOrPendingRequestCount);
        }

        [Fact]
        [Trait("Jira", "CSMS-114")]
        [Trait("Area", "AdminCreatedUsers")]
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
        [Trait("Jira", "CSMS-124")]
        [Trait("Area", "WorkspaceScopedChannels")]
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
        [Trait("Jira", "CSMS-124")]
        [Trait("Area", "WorkspaceScopedMessages")]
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
}