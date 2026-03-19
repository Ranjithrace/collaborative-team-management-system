using System.Collections.Generic;
using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public Workspace Workspace { get; set; } = new();

        public Channel? SelectedChannel { get; set; }

        public List<Message> Messages { get; set; } = new();

        public int LoadedMessageCount { get; set; }

        public bool HasOlderMessages { get; set; }

        public int PageSize { get; set; } = 10;

        public bool HasSelectedChannel => SelectedChannel is not null;

        public SendMessageViewModel SendMessage { get; set; } = new();
    }
}