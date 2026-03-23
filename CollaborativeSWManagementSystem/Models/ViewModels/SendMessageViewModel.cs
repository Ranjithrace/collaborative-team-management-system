using System.ComponentModel.DataAnnotations;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class SendMessageViewModel
    {
        [Required(ErrorMessage = "Channel is required.")]
        public int ChannelId { get; set; }

        [Required(ErrorMessage = "Message cannot be empty.")]
        [StringLength(MessageConstraints.MaxMessageLength, ErrorMessage = "Message exceeds the maximum allowed length.")]
        public string Message { get; set; } = string.Empty;
    }
}