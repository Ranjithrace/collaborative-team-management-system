using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public Workspace Workspace { get; set; } = new();

        public Channel? SelectedChannel { get; set; }
    }
}