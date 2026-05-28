using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Models.Auth;
using CollaborativeSWManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Controllers
{
    public partial class HomeController
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var actionName = context.ActionDescriptor.RouteValues["action"];

            var allowedWhilePasswordChangeRequired = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                nameof(Login),
                nameof(Logout),
                nameof(ChangePassword),
                nameof(ForgotPassword),
                nameof(Error),
                nameof(GetThemePreference),
                nameof(SaveThemePreference)
            };

            if (allowedWhilePasswordChangeRequired.Contains(actionName ?? string.Empty))
            {
                base.OnActionExecuting(context);
                return;
            }

            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);

            if (authenticatedUser is not null &&
                IsPasswordChangeRequiredForUser(authenticatedUser.UserId))
            {
                context.Result = RedirectToAction(nameof(ChangePassword));
                return;
            }

            base.OnActionExecuting(context);
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordRequestViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ForgotPassword(ForgotPasswordRequestViewModel model)
        {
            var submittedUsername = model.Username?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(submittedUsername))
            {
                TempData["ForgotPasswordStatusMessage"] =
                    "Enter your username so the request can be checked by a workspace Owner or Admin.";

                return View(new ForgotPasswordRequestViewModel());
            }

            var userEntity = _dbContext.Users
                .FirstOrDefault(user => EF.Functions.Collate(user.Username, "NOCASE") == submittedUsername);

            if (userEntity is not null)
            {
                userEntity.PasswordResetRequestedAt = DateTimeOffset.UtcNow;
                _dbContext.SaveChanges();
            }

            TempData["ForgotPasswordStatusMessage"] =
                "If this username exists, a password reset request is now visible to workspace Owners/Admins. Email recovery is not implemented in CSMS.";

            return View(new ForgotPasswordRequestViewModel());
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);

            if (authenticatedUser is null)
            {
                return RedirectToAction(nameof(Login), new
                {
                    returnUrl = GetCurrentLocalReturnUrl()
                });
            }

            var requiresPasswordChange = IsPasswordChangeRequiredForUser(authenticatedUser.UserId);

            return View(new ChangePasswordViewModel
            {
                IsForcedChange = requiresPasswordChange,
                PasswordRequirementsText = PasswordRequirements.Describe()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);

            if (authenticatedUser is null)
            {
                return RedirectToAction(nameof(Login));
            }

            var userEntity = _dbContext.Users.FirstOrDefault(user => user.Id == authenticatedUser.UserId);

            if (userEntity is null)
            {
                _userSessionService.ClearAuthenticatedUser(HttpContext);
                return RedirectToAction(nameof(Login));
            }

            var validationMessages = new List<string>();

            if (!_passwordHashService.VerifyPassword(userEntity.PasswordHash, model.CurrentPassword ?? string.Empty))
            {
                validationMessages.Add("Current password is incorrect.");
            }

            validationMessages.AddRange(PasswordRequirements.Validate(model.NewPassword));

            if (!string.Equals(model.NewPassword, model.ConfirmPassword, StringComparison.Ordinal))
            {
                validationMessages.Add("New password and confirmation password do not match.");
            }

            if (validationMessages.Any())
            {
                model.CurrentPassword = string.Empty;
                model.NewPassword = string.Empty;
                model.ConfirmPassword = string.Empty;
                model.IsForcedChange = userEntity.RequiresPasswordChange;
                model.PasswordRequirementsText = PasswordRequirements.Describe();

                ViewData["PasswordValidationMessages"] = validationMessages;

                return View(model);
            }

            userEntity.PasswordHash = _passwordHashService.HashPassword(model.NewPassword);
            userEntity.RequiresPasswordChange = false;

            _dbContext.SaveChanges();

            _userSessionService.SetAuthenticatedUser(HttpContext, new AuthenticatedUserSession
            {
                UserId = userEntity.Id,
                Username = userEntity.Username,
                RequiresPasswordChange = false
            });

            TempData["MessageManagementStatusMessage"] = "Password was changed successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetWorkspaceMemberPassword(
            int membershipId,
            string temporaryPassword,
            string confirmTemporaryPassword)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
            }

            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);
            var authenticatedUserId = authenticatedUser is null
                ? null
                : ResolveAuthenticatedUserId(authenticatedUser);

            if (authenticatedUserId is null)
            {
                return RedirectToAction(nameof(Login));
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();

            if (workspaceSelectionContext.SelectedWorkspace is null ||
                !CanManageSelectedWorkspaceMemberships(workspaceSelectionContext.SelectedWorkspaceRole))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    WorkspaceMemberManagementAccessDeniedMessage;

                return RedirectToAction(nameof(Index));
            }

            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace.Id;

            var membership = _dbContext.WorkspaceMemberships
                .Include(workspaceMembership => workspaceMembership.User)
                .FirstOrDefault(workspaceMembership =>
                    workspaceMembership.Id == membershipId &&
                    workspaceMembership.WorkspaceId == selectedWorkspaceId);

            if (membership is null)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Workspace member was not found.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (membership.UserId == authenticatedUserId.Value)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Use the normal change-password page to change your own password.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (!WorkspacePermissionRules.CanResetWorkspaceMemberPassword(
                    workspaceSelectionContext.SelectedWorkspaceRole,
                    membership.Role))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "You do not have permission to reset this member's password.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            var validationMessages = PasswordRequirements.Validate(temporaryPassword).ToList();

            if (!string.Equals(temporaryPassword, confirmTemporaryPassword, StringComparison.Ordinal))
            {
                validationMessages.Add("Temporary password and confirmation password do not match.");
            }

            if (validationMessages.Any())
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    string.Join(" ", validationMessages);

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            membership.User.PasswordHash = _passwordHashService.HashPassword(temporaryPassword);
            membership.User.RequiresPasswordChange = true;
            membership.User.PasswordResetRequestedAt = null;

            _dbContext.SaveChanges();

            TempData["WorkspaceMembershipManagementStatusMessage"] =
                $"Temporary password was set for '{membership.User.Username}'. The user must change it on next login.";

            return RedirectToAction(nameof(AdminMembershipManagement));
        }

        private bool IsPasswordChangeRequiredForUser(int userId)
        {
            if (userId <= 0)
            {
                return false;
            }

            return _dbContext.Users
                .AsNoTracking()
                .Where(user => user.Id == userId)
                .Select(user => user.RequiresPasswordChange)
                .FirstOrDefault();
        }
    }
}


