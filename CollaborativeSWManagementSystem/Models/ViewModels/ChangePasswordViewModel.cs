namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class ChangePasswordViewModel
    {
        public string CurrentPassword { get; set; } = string.Empty;

        public string NewPassword { get; set; } = string.Empty;

        public string ConfirmPassword { get; set; } = string.Empty;

        public bool IsForcedChange { get; set; }

        public string PasswordRequirementsText { get; set; } = string.Empty;
    }
}