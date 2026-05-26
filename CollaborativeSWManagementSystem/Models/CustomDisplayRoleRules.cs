using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CollaborativeSWManagementSystem.Models
{
    public static class CustomDisplayRoleRules
    {
        public const int MaxRoleNameLength = 40;

        private static readonly HashSet<string> ProtectedBuiltInRoleNames = new(
            new[] { "Owner", "Admin", "Member", "Coder" },
            StringComparer.OrdinalIgnoreCase);

        public static bool IsProtectedBuiltInRoleName(string roleName)
        {
            return ProtectedBuiltInRoleNames.Contains((roleName ?? string.Empty).Trim());
        }

        public static bool IsValidColorHex(string colorHex)
        {
            return Regex.IsMatch(
                colorHex ?? string.Empty,
                "^#[0-9a-fA-F]{6}$",
                RegexOptions.CultureInvariant);
        }

        public static string NormalizeColorHex(string colorHex)
        {
            var trimmed = (colorHex ?? string.Empty).Trim();

            return IsValidColorHex(trimmed)
                ? trimmed.ToUpperInvariant()
                : "#2563EB";
        }

        public static string GetReadableTextColor(string colorHex)
        {
            var normalized = NormalizeColorHex(colorHex).TrimStart('#');

            var red = int.Parse(normalized.Substring(0, 2), NumberStyles.HexNumber);
            var green = int.Parse(normalized.Substring(2, 2), NumberStyles.HexNumber);
            var blue = int.Parse(normalized.Substring(4, 2), NumberStyles.HexNumber);

            var brightness = (red * 299 + green * 587 + blue * 114) / 1000;

            return brightness >= 145 ? "#111827" : "#FFFFFF";
        }
    }
}
