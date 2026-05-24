namespace CollaborativeSWManagementSystem.Models
{
    public static class PasswordRequirements
    {
        public const int MinimumLength = 8;
        public const int MaximumLength = 100;

        public static IReadOnlyList<string> Validate(string? password)
        {
            var errors = new List<string>();
            var value = password ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                errors.Add("Password is required.");
                return errors;
            }

            if (value.Length < MinimumLength)
            {
                errors.Add($"Password must be at least {MinimumLength} characters long.");
            }

            if (value.Length > MaximumLength)
            {
                errors.Add($"Password must be {MaximumLength} characters or fewer.");
            }

            if (!value.Any(char.IsUpper))
            {
                errors.Add("Password must contain at least one uppercase letter.");
            }

            if (!value.Any(char.IsLower))
            {
                errors.Add("Password must contain at least one lowercase letter.");
            }

            if (!value.Any(char.IsDigit))
            {
                errors.Add("Password must contain at least one number.");
            }

            if (!value.Any(character => !char.IsLetterOrDigit(character)))
            {
                errors.Add("Password must contain at least one special character.");
            }

            return errors;
        }

        public static bool IsValid(string? password)
        {
            return Validate(password).Count == 0;
        }

        public static string Describe()
        {
            return $"Password must be {MinimumLength}-{MaximumLength} characters and include uppercase, lowercase, number, and special character.";
        }
    }
}
