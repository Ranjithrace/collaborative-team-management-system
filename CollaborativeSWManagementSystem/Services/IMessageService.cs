using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IMessageService
    {
        PagedMessagesResult GetLatestMessages(int workspaceId, int channelId, int take);

        PagedMessagesResult GetOlderMessages(int workspaceId, int channelId, int loadedCount, int take);

        bool AddMessage(int workspaceId, int channelId, string text, string authorUsername);

        MessageActionResult EditMessage(
            int workspaceId,
            int channelId,
            int messageId,
            int actingUserId,
            WorkspaceRole? actingWorkspaceRole,
            string content);

        MessageActionResult DeleteMessage(
            int workspaceId,
            int channelId,
            int messageId,
            int actingUserId,
            WorkspaceRole? actingWorkspaceRole);
    }
}