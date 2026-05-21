using System.Text.RegularExpressions;

namespace CollaborativeSWManagementSystem.Models
{
    public static class InputValidationRules
    {
        public static bool HasRequiredText(string? value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        public static bool IsWithinMaxLength(string? value, int maxLength)
        {
            var normalizedValue = value?.Trim() ?? string.Empty;

            return normalizedValue.Length <= maxLength;
        }

        public static string NormalizeTextForComparison(string? value)
        {
            return Regex.Replace((value ?? string.Empty).Trim(), @"\s+", " ").ToLowerInvariant();
        }
    }
}