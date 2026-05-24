using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IWorkspaceService
    {
        Workspace GetDefaultWorkspace();

        WorkspaceSelectionContext GetWorkspaceSelectionContextForUser(int userId, int? preferredWorkspaceId = null);

        Workspace CreateWorkspaceForUser(int userId, string workspaceName);

        Workspace RenameWorkspace(int workspaceId, string newName);

        void DeleteWorkspace(int workspaceId);

        Channel AddChannel(int workspaceId, string name);

        Channel RenameChannel(int workspaceId, int channelId, string newName);
    }
}