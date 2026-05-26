using System;
using System.Collections.Generic;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class MessageSearchViewModel
    {
        public string Query { get; set; } = string.Empty;

        public int? SelectedWorkspaceId { get; set; }

        public string SelectedWorkspaceName { get; set; } = string.Empty;

        public bool HasSelectedWorkspace { get; set; }

        public bool HasSearched { get; set; }

        public string ValidationMessage { get; set; } = string.Empty;

        public int MaxResults { get; set; } = 50;

        public List<MessageSearchResultViewModel> Results { get; set; } = new();

        public bool HasResults => Results.Count > 0;
    }

    public class MessageSearchResultViewModel
    {
        public int MessageId { get; set; }

        public int ChannelId { get; set; }

        public string ChannelName { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }

        public string Snippet { get; set; } = string.Empty;

        public string CreatedAtDisplay => CreatedAt.ToLocalTime().ToString("dd MMM yyyy HH:mm");
    }
}
