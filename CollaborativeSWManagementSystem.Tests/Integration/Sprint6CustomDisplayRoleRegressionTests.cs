using System;
using System.Linq;
using CollaborativeSWManagementSystem.Data.Entities;
using CollaborativeSWManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Integration
{
    [Trait("Jira", "CSMS-154")]
    [Trait("Jira", "CSMS-160")]
    [Trait("Area", "Sprint6CustomDisplayRoleRegression")]
    public class Sprint6CustomDisplayRoleRegressionTests
    {
        [Fact]
        public void MessageService_ReturnsAssignedCustomDisplayRoleBadgeForAuthor()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var customRole = new CustomWorkspaceDisplayRole
            {
                WorkspaceId = IntegrationTestDatabase.DefaultWorkspaceId,
                Name = "Designer",
                ColorHex = "#FFFFFF",
                CreatedAt = DateTimeOffset.UtcNow
            };

            dbContext.CustomWorkspaceDisplayRoles.Add(customRole);
            dbContext.SaveChanges();

            var membership = dbContext.WorkspaceMemberships.Single(workspaceMembership =>
                workspaceMembership.UserId == IntegrationTestDatabase.WorkspaceMemberUserId &&
                workspaceMembership.WorkspaceId == IntegrationTestDatabase.DefaultWorkspaceId);
            membership.CustomDisplayRoleId = customRole.Id;
            dbContext.SaveChanges();

            var messageService = new MessageService(dbContext);
            var saved = messageService.AddMessage(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                "Custom role badge message",
                "workspace-member");

            var messages = messageService.GetLatestMessages(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                20);
            var message = messages.Messages.Single(item => item.Content == "Custom role badge message");

            Assert.True(saved);
            Assert.Equal("Designer", message.CustomDisplayRoleName);
            Assert.Equal("#FFFFFF", message.CustomDisplayRoleColorHex);
            Assert.Equal("#111827", message.CustomDisplayRoleTextColor);
            Assert.True(message.HasCustomDisplayRole);
        }

        [Fact]
        public void DeletingCustomDisplayRole_ClearsMembershipAssignmentThroughDatabaseFallback()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var customRole = new CustomWorkspaceDisplayRole
            {
                WorkspaceId = IntegrationTestDatabase.DefaultWorkspaceId,
                Name = "Temp Role",
                ColorHex = "#000000",
                CreatedAt = DateTimeOffset.UtcNow
            };

            dbContext.CustomWorkspaceDisplayRoles.Add(customRole);
            dbContext.SaveChanges();

            var membership = dbContext.WorkspaceMemberships.Single(workspaceMembership =>
                workspaceMembership.UserId == IntegrationTestDatabase.WorkspaceMemberUserId &&
                workspaceMembership.WorkspaceId == IntegrationTestDatabase.DefaultWorkspaceId);
            membership.CustomDisplayRoleId = customRole.Id;
            dbContext.SaveChanges();

            dbContext.CustomWorkspaceDisplayRoles.Remove(customRole);
            dbContext.SaveChanges();

            var updatedMembership = dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Single(workspaceMembership =>
                    workspaceMembership.UserId == IntegrationTestDatabase.WorkspaceMemberUserId &&
                    workspaceMembership.WorkspaceId == IntegrationTestDatabase.DefaultWorkspaceId);

            Assert.Null(updatedMembership.CustomDisplayRoleId);
        }
    }
}   