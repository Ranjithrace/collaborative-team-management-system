using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Services
{
    public interface IMessageService
    {
        PagedMessagesResult GetLatestMessages(int channelId, int take);

        PagedMessagesResult GetOlderMessages(int channelId, int loadedCount, int take);

        bool AddMessage(int channelId, string text, string authorUsername);
    }
}