using System.ComponentModel.DataAnnotations;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class SendMessageViewModel
    {
        [Required(ErrorMessage = "Channel is required.")]
        public int ChannelId { get; set; }

        [Required(ErrorMessage = "Message cannot be empty.")]
        public string Message { get; set; } = string.Empty;
    }
}