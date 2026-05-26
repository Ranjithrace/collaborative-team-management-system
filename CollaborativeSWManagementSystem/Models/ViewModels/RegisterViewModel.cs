using System.ComponentModel.DataAnnotations;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string PasswordRequirementsText { get; set; } = string.Empty;
    }
}