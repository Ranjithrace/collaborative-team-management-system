using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IWorkspaceService
    {
        Workspace GetDefaultWorkspace();

        WorkspaceSelectionContext GetWorkspaceSelectionContextForUser(int userId);

        Channel AddChannel(int workspaceId, string name);

        Channel RenameChannel(int workspaceId, int channelId, string newName);
    }
}