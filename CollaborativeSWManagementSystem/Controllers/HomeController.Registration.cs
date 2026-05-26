using CollaborativeSWManagementSystem.Data.Entities;
using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Controllers
{
    public partial class HomeController
    {
        [HttpGet]
        public IActionResult Register()
        {
            if (_userSessionService.IsAuthenticated(HttpContext))
            {
                return RedirectToAction(nameof(Index));
            }

            return View(new RegisterViewModel
            {
                PasswordRequirementsText = PasswordRequirements.Describe()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (_userSessionService.IsAuthenticated(HttpContext))
            {
                return RedirectToAction(nameof(Index));
            }

            var submittedUsername = model.Username ?? string.Empty;
            var username = submittedUsername.Trim();
            var password = model.Password ?? string.Empty;
            var confirmPassword = model.ConfirmPassword ?? string.Empty;

            var validationMessages = new List<string>();

            if (string.IsNullOrWhiteSpace(username))
            {
                validationMessages.Add("Username is required.");
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                var duplicateUsernameExists = _dbContext.Users
                    .AsNoTracking()
                    .Any(user => EF.Functions.Collate(user.Username, "NOCASE") == username);

                if (duplicateUsernameExists)
                {
                    validationMessages.Add("Username is already in use.");
                }
            }

            validationMessages.AddRange(PasswordRequirements.Validate(password));

            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                validationMessages.Add("Confirm password is required.");
            }
            else if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                validationMessages.Add("Password and confirm password must match.");
            }

            if (validationMessages.Any())
            {
                model.Username = submittedUsername;
                model.Password = string.Empty;
                model.ConfirmPassword = string.Empty;
                model.PasswordRequirementsText = PasswordRequirements.Describe();

                ViewData["RegisterValidationMessages"] = validationMessages;

                return View(model);
            }

            var user = new User
            {
                Username = username,
                PasswordHash = _passwordHashService.HashPassword(password),
                Role = LegacyGlobalRoleCompatibility.DefaultNewUserRole,
                RequiresPasswordChange = false
            };

            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();

            TempData["RegistrationSuccessMessage"] =
                "Registration completed successfully. You can now log in with your new account.";

            return RedirectToAction(nameof(Login));
        }
    }
}