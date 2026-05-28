using CollaborativeSWManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CollaborativeSWManagementSystem.Controllers
{
    public partial class HomeController
    {
        private const int MaxThemePreferenceLength = 80;
        private const int MaxThemeCustomColorsJsonLength = 4000;

        private static readonly HashSet<string> AllowedThemePreferenceIds = new(StringComparer.OrdinalIgnoreCase)
        {
            "default",
            "light",
            "discord",
            "midnight",
            "beige",
            "rose",
            "emerald",
            "ocean",
            "cyberpunk",
            "lavender",
            "graphite",
            "forest",
            "sunset",
            "coffee",
            "nord",
            "terminal",
            "custom",
            "animated-singularity",
            "animated-razer",
            "animated-neon-rain",
            "animated-aurora",
            "animated-solar"
        };

        private static readonly HashSet<string> AllowedCustomThemeVariables = new(StringComparer.Ordinal)
        {
            "--csms-theme-bg",
            "--csms-theme-topbar",
            "--csms-theme-sidebar",
            "--csms-theme-sidebar-soft",
            "--csms-theme-card",
            "--csms-theme-soft",
            "--csms-theme-soft-2",
            "--csms-theme-text",
            "--csms-theme-muted",
            "--csms-theme-border",
            "--csms-theme-accent",
            "--csms-theme-accent-2",
            "--csms-theme-accent-soft",
            "--csms-theme-accent-text",
            "--csms-theme-sidebar-text",
            "--csms-theme-sidebar-muted"
        };

        [HttpGet]
        public IActionResult GetThemePreference()
        {
            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);

            if (authenticatedUser is null)
            {
                return Json(new
                {
                    isAuthenticated = false,
                    themePreference = string.Empty,
                    themeCustomColorsJson = string.Empty
                });
            }

            var preference = _dbContext.Users
                .AsNoTracking()
                .Where(user => user.Id == authenticatedUser.UserId)
                .Select(user => new
                {
                    user.ThemePreference,
                    user.ThemeCustomColorsJson
                })
                .FirstOrDefault();

            if (preference is null)
            {
                return Json(new
                {
                    isAuthenticated = false,
                    themePreference = string.Empty,
                    themeCustomColorsJson = string.Empty
                });
            }

            return Json(new
            {
                isAuthenticated = true,
                themePreference = preference.ThemePreference ?? string.Empty,
                themeCustomColorsJson = preference.ThemeCustomColorsJson ?? string.Empty
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveThemePreference(ThemePreferenceRequest request)
        {
            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);

            if (authenticatedUser is null)
            {
                return Unauthorized();
            }

            var themePreference = request.ThemePreference?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(themePreference))
            {
                themePreference = "default";
            }

            if (themePreference.Length > MaxThemePreferenceLength)
            {
                return BadRequest("Theme preference is too long.");
            }

            if (!AllowedThemePreferenceIds.Contains(themePreference))
            {
                return BadRequest("Theme preference is not supported.");
            }

            var themeCustomColorsJson = string.Empty;

            if (themePreference.Equals("custom", StringComparison.OrdinalIgnoreCase))
            {
                themeCustomColorsJson = NormalizeThemeCustomColorsJson(request.ThemeCustomColorsJson);

                if (themeCustomColorsJson.Length > MaxThemeCustomColorsJsonLength)
                {
                    return BadRequest("Custom theme color data is too long.");
                }
            }

            var user = _dbContext.Users.FirstOrDefault(user => user.Id == authenticatedUser.UserId);

            if (user is null)
            {
                return Unauthorized();
            }

            user.ThemePreference = themePreference;
            user.ThemeCustomColorsJson = themeCustomColorsJson;

            _dbContext.SaveChanges();

            return Json(new
            {
                success = true,
                themePreference,
                themeCustomColorsJson
            });
        }

        private static string NormalizeThemeCustomColorsJson(string? submittedJson)
        {
            var rawJson = submittedJson?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(rawJson))
            {
                return string.Empty;
            }

            if (rawJson.Length > MaxThemeCustomColorsJsonLength)
            {
                return rawJson;
            }

            try
            {
                using var document = JsonDocument.Parse(rawJson);

                if (document.RootElement.ValueKind != JsonValueKind.Object)
                {
                    return string.Empty;
                }

                var normalized = new SortedDictionary<string, string>(StringComparer.Ordinal);

                foreach (var property in document.RootElement.EnumerateObject())
                {
                    var variableName = property.Name.Trim();

                    if (!AllowedCustomThemeVariables.Contains(variableName))
                    {
                        continue;
                    }

                    if (property.Value.ValueKind != JsonValueKind.String)
                    {
                        continue;
                    }

                    var colorValue = property.Value.GetString()?.Trim() ?? string.Empty;

                    if (!IsValidHexColor(colorValue))
                    {
                        continue;
                    }

                    normalized[variableName] = colorValue;
                }

                if (normalized.Count == 0)
                {
                    return string.Empty;
                }

                return JsonSerializer.Serialize(normalized);
            }
            catch (JsonException)
            {
                return string.Empty;
            }
        }

        private static bool IsValidHexColor(string value)
        {
            if (value.Length != 7 || value[0] != '#')
            {
                return false;
            }

            for (var index = 1; index < value.Length; index++)
            {
                var character = value[index];

                var isDigit = character >= '0' && character <= '9';
                var isLowerHex = character >= 'a' && character <= 'f';
                var isUpperHex = character >= 'A' && character <= 'F';

                if (!isDigit && !isLowerHex && !isUpperHex)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
