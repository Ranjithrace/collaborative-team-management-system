using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IWorkspaceService
    {
        Workspace GetDefaultWorkspace();
        Channel AddChannel(string name);
        Channel RenameChannel(int channelId, string newName);
    }
}