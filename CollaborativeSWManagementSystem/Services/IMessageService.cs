using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IMessageService
    {
        PagedMessagesResult GetLatestMessages(int workspaceId, int channelId, int take);

        PagedMessagesResult GetOlderMessages(int workspaceId, int channelId, int loadedCount, int take);

        bool AddMessage(int workspaceId, int channelId, string text, string authorUsername);

        int AddAttachmentMessage(int workspaceId, int channelId, int authorUserId, string originalFileName);

        MessageActionResult EditMessage(
            int workspaceId,
            int channelId,
            int messageId,
            int actingUserId,
            string content);

        MessageActionResult DeleteMessage(
            int workspaceId,
            int channelId,
            int messageId,
            int actingUserId);
    }
}