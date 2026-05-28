using System.Linq;
using CollaborativeSWManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Integration
{
    [Trait("Jira", "CSMS-154")]
    [Trait("Jira", "CSMS-164")]
    [Trait("Area", "Sprint6MessageEditDeleteRegression")]
    public class Sprint6MessageRegressionTests
    {
        [Fact]
        public void EditMessage_ByAuthor_UpdatesContentAndEditedTimestamp()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var messageService = new MessageService(dbContext);
            var messageId = AddMessageAndReturnId(
                messageService,
                dbContext,
                "workspace-member",
                "Original editable message");

            var result = messageService.EditMessage(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                messageId,
                IntegrationTestDatabase.WorkspaceMemberUserId,
                " Edited content ");

            var storedMessage = dbContext.Messages
                .AsNoTracking()
                .Single(message => message.Id == messageId);

            Assert.True(result.Success);
            Assert.Equal("Edited content", storedMessage.Content);
            Assert.NotNull(storedMessage.EditedAt);
        }

        [Fact]
        public void EditMessage_ByNonAuthor_ReturnsFailureAndDoesNotChangeContent()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var messageService = new MessageService(dbContext);
            var messageId = AddMessageAndReturnId(
                messageService,
                dbContext,
                "workspace-member",
                "Do not edit me");

            var result = messageService.EditMessage(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                messageId,
                IntegrationTestDatabase.WorkspaceCoderUserId,
                "Unauthorized edit");

            var storedMessage = dbContext.Messages
                .AsNoTracking()
                .Single(message => message.Id == messageId);

            Assert.False(result.Success);
            Assert.Equal("You can only edit your own messages.", result.Message);
            Assert.Equal("Do not edit me", storedMessage.Content);
            Assert.Null(storedMessage.EditedAt);
        }

        [Fact]
        public void DeleteMessage_ByOwnerOrAdminForAnotherUser_SoftDeletesMessage()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var messageService = new MessageService(dbContext);
            var messageId = AddMessageAndReturnId(
                messageService,
                dbContext,
                "workspace-member",
                "Moderation delete target");

            var result = messageService.DeleteMessage(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                messageId,
                IntegrationTestDatabase.WorkspaceAdminUserId);

            var storedMessage = dbContext.Messages
                .AsNoTracking()
                .Single(message => message.Id == messageId);
            var visibleMessages = messageService.GetLatestMessages(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                20);

            Assert.True(result.Success);
            Assert.True(storedMessage.IsDeleted);
            Assert.NotNull(storedMessage.DeletedAt);
            Assert.DoesNotContain(visibleMessages.Messages, message => message.Id == messageId);
        }

        [Fact]
        public void DeleteMessage_ByNonAuthorMemberOrCoder_ReturnsFailureAndKeepsMessageVisible()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var messageService = new MessageService(dbContext);
            var messageId = AddMessageAndReturnId(
                messageService,
                dbContext,
                "workspace-member",
                "Protected member message");

            var result = messageService.DeleteMessage(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                messageId,
                IntegrationTestDatabase.WorkspaceCoderUserId);

            var storedMessage = dbContext.Messages
                .AsNoTracking()
                .Single(message => message.Id == messageId);
            var visibleMessages = messageService.GetLatestMessages(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                20);

            Assert.False(result.Success);
            Assert.Equal("You do not have permission to delete this message.", result.Message);
            Assert.False(storedMessage.IsDeleted);
            Assert.Contains(visibleMessages.Messages, message => message.Id == messageId);
        }

        [Fact]
        public void EditMessage_WithWrongWorkspaceChannelScope_ReturnsFailureAndDoesNotUpdateMessage()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var messageService = new MessageService(dbContext);
            var messageId = AddMessageAndReturnId(
                messageService,
                dbContext,
                "workspace-member",
                "Scoped edit target");

            var result = messageService.EditMessage(
                IntegrationTestDatabase.RequestableWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                messageId,
                IntegrationTestDatabase.WorkspaceMemberUserId,
                "Cross workspace edit");

            var storedMessage = dbContext.Messages
                .AsNoTracking()
                .Single(message => message.Id == messageId);

            Assert.False(result.Success);
            Assert.Equal("Message was not found in the selected workspace/channel.", result.Message);
            Assert.Equal("Scoped edit target", storedMessage.Content);
        }

        [Fact]
        public void GetLatestMessages_ExcludesSoftDeletedMessages()
        {
            using var database = new IntegrationTestDatabase();
            using var dbContext = database.CreateContext();
            var messageService = new MessageService(dbContext);
            var messageId = AddMessageAndReturnId(
                messageService,
                dbContext,
                "workspace-member",
                "Deleted messages should be hidden");

            var deleteResult = messageService.DeleteMessage(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                messageId,
                IntegrationTestDatabase.WorkspaceMemberUserId);
            var messages = messageService.GetLatestMessages(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                20);

            Assert.True(deleteResult.Success);
            Assert.DoesNotContain(messages.Messages, message => message.Id == messageId);
        }

        private static int AddMessageAndReturnId(
            MessageService messageService,
            Microsoft.EntityFrameworkCore.DbContext dbContext,
            string authorUsername,
            string content)
        {
            var saved = messageService.AddMessage(
                IntegrationTestDatabase.DefaultWorkspaceId,
                IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId,
                content,
                authorUsername);

            Assert.True(saved);

            return dbContext.Set<CollaborativeSWManagementSystem.Data.Entities.Message>()
                .AsNoTracking()
                .Where(message =>
                    message.WorkspaceId == IntegrationTestDatabase.DefaultWorkspaceId &&
                    message.ChannelId == IntegrationTestDatabase.DefaultWorkspaceGeneralChannelId &&
                    message.Content == content)
                .OrderByDescending(message => message.Id)
                .Select(message => message.Id)
                .First();
        }
    }
}