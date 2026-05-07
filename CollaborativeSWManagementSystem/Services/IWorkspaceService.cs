using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IWorkspaceService
    {
        Workspace GetDefaultWorkspace();

        WorkspaceSelectionContext GetWorkspaceSelectionContextForUser(int userId);

        Channel AddChannel(string name);

        Channel RenameChannel(int channelId, string newName);
    }
}