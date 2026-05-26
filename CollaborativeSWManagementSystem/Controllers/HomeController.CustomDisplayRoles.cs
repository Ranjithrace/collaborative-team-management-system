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
        public IActionResult CustomDisplayRoles()
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();

            SetSelectedWorkspaceRoleForLayout(workspaceSelectionContext.SelectedWorkspaceRole);

            if (workspaceSelectionContext.SelectedWorkspace is null)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "A selected workspace is required before custom display roles can be managed.";

                return RedirectToAction(nameof(Index));
            }

            if (!CanManageSelectedWorkspaceMemberships(workspaceSelectionContext.SelectedWorkspaceRole))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "You do not have permission to manage custom display roles in the selected workspace. Only workspace Owners and Admins can manage custom display roles.";

                return RedirectToAction(nameof(Index));
            }

            return View(BuildCustomDisplayRolesViewModel(workspaceSelectionContext));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateCustomDisplayRole(string roleName, string roleColorHex)
        {
            var accessCheck = ValidateCustomDisplayRoleManagementAccess(out var workspaceSelectionContext);
            if (accessCheck is not null)
            {
                return accessCheck;
            }

            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace!.Id;
            var trimmedRoleName = (roleName ?? string.Empty).Trim();
            var trimmedColor = (roleColorHex ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(trimmedRoleName))
            {
                TempData["CustomDisplayRoleStatusMessage"] = "Custom display role name is required.";
                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            if (trimmedRoleName.Length > CustomDisplayRoleRules.MaxRoleNameLength)
            {
                TempData["CustomDisplayRoleStatusMessage"] =
                    $"Custom display role name must be {CustomDisplayRoleRules.MaxRoleNameLength} characters or fewer.";

                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            if (CustomDisplayRoleRules.IsProtectedBuiltInRoleName(trimmedRoleName))
            {
                TempData["CustomDisplayRoleStatusMessage"] =
                    "Built-in workspace role names are protected and cannot be recreated as custom display roles.";

                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            if (!CustomDisplayRoleRules.IsValidColorHex(trimmedColor))
            {
                TempData["CustomDisplayRoleStatusMessage"] =
                    "Please choose a valid role color.";

                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            var duplicateNameExists = _dbContext.CustomWorkspaceDisplayRoles
                .AsNoTracking()
                .Where(role => role.WorkspaceId == selectedWorkspaceId)
                .Select(role => role.Name)
                .ToList()
                .Any(existingName =>
                    string.Equals(existingName, trimmedRoleName, StringComparison.OrdinalIgnoreCase));

            if (duplicateNameExists)
            {
                TempData["CustomDisplayRoleStatusMessage"] =
                    "A custom display role with this name already exists in the selected workspace.";

                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            _dbContext.CustomWorkspaceDisplayRoles.Add(new CustomWorkspaceDisplayRole
            {
                WorkspaceId = selectedWorkspaceId,
                Name = trimmedRoleName,
                ColorHex = CustomDisplayRoleRules.NormalizeColorHex(trimmedColor),
                CreatedAt = DateTimeOffset.UtcNow
            });

            _dbContext.SaveChanges();

            TempData["CustomDisplayRoleStatusMessage"] =
                $"Custom display role '{trimmedRoleName}' was created.";

            return RedirectToAction(nameof(CustomDisplayRoles));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignCustomDisplayRole(int membershipId, int? customDisplayRoleId)
        {
            var accessCheck = ValidateCustomDisplayRoleManagementAccess(out var workspaceSelectionContext);
            if (accessCheck is not null)
            {
                return accessCheck;
            }

            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace!.Id;

            var membership = _dbContext.WorkspaceMemberships
                .Include(item => item.User)
                .FirstOrDefault(item =>
                    item.Id == membershipId &&
                    item.WorkspaceId == selectedWorkspaceId);

            if (membership is null)
            {
                TempData["CustomDisplayRoleStatusMessage"] =
                    "Workspace member was not found.";

                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            if (customDisplayRoleId is null or <= 0)
            {
                membership.CustomDisplayRoleId = null;
                _dbContext.SaveChanges();

                TempData["CustomDisplayRoleStatusMessage"] =
                    $"Custom display role assignment was cleared for {membership.User.Username}. The member now falls back to Member-level display.";

                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            var customRoleExists = _dbContext.CustomWorkspaceDisplayRoles
                .AsNoTracking()
                .Any(role =>
                    role.Id == customDisplayRoleId.Value &&
                    role.WorkspaceId == selectedWorkspaceId);

            if (!customRoleExists)
            {
                TempData["CustomDisplayRoleStatusMessage"] =
                    "Custom display role was not found in the selected workspace.";

                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            membership.CustomDisplayRoleId = customDisplayRoleId.Value;
            _dbContext.SaveChanges();

            TempData["CustomDisplayRoleStatusMessage"] =
                $"Custom display role assignment was updated for {membership.User.Username}.";

            return RedirectToAction(nameof(CustomDisplayRoles));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCustomDisplayRole(int customDisplayRoleId)
        {
            var accessCheck = ValidateCustomDisplayRoleManagementAccess(out var workspaceSelectionContext);
            if (accessCheck is not null)
            {
                return accessCheck;
            }

            if (customDisplayRoleId <= 0)
            {
                TempData["CustomDisplayRoleStatusMessage"] =
                    "Built-in workspace roles are protected and cannot be deleted from custom display-role management.";

                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace!.Id;

            var customRole = _dbContext.CustomWorkspaceDisplayRoles
                .FirstOrDefault(role =>
                    role.Id == customDisplayRoleId &&
                    role.WorkspaceId == selectedWorkspaceId);

            if (customRole is null)
            {
                TempData["CustomDisplayRoleStatusMessage"] =
                    "Custom display role was not found in the selected workspace.";

                return RedirectToAction(nameof(CustomDisplayRoles));
            }

            var affectedMemberships = _dbContext.WorkspaceMemberships
                .Where(membership =>
                    membership.WorkspaceId == selectedWorkspaceId &&
                    membership.CustomDisplayRoleId == customRole.Id)
                .ToList();

            foreach (var membership in affectedMemberships)
            {
                membership.CustomDisplayRoleId = null;
            }

            var deletedRoleName = customRole.Name;

            _dbContext.CustomWorkspaceDisplayRoles.Remove(customRole);
            _dbContext.SaveChanges();

            TempData["CustomDisplayRoleStatusMessage"] =
                $"Custom display role '{deletedRoleName}' was deleted. Affected members now fall back to Member-level display.";

            return RedirectToAction(nameof(CustomDisplayRoles));
        }

        private IActionResult? ValidateCustomDisplayRoleManagementAccess(
            out WorkspaceSelectionContext workspaceSelectionContext)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                workspaceSelectionContext = new WorkspaceSelectionContext();
                return unauthenticatedRedirect;
            }

            workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();

            if (workspaceSelectionContext.SelectedWorkspace is null ||
                !CanManageSelectedWorkspaceMemberships(workspaceSelectionContext.SelectedWorkspaceRole))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "You do not have permission to manage custom display roles in the selected workspace. Only workspace Owners and Admins can manage custom display roles.";

                return RedirectToAction(nameof(Index));
            }

            return null;
        }

        private CustomDisplayRolesViewModel BuildCustomDisplayRolesViewModel(
            WorkspaceSelectionContext workspaceSelectionContext)
        {
            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace!.Id;

            var customRoles = _dbContext.CustomWorkspaceDisplayRoles
                .AsNoTracking()
                .Where(role => role.WorkspaceId == selectedWorkspaceId)
                .OrderBy(role => role.Name)
                .Select(role => new CustomDisplayRoleViewModel
                {
                    Id = role.Id,
                    Name = role.Name,
                    ColorHex = role.ColorHex,
                    TextColorHex = CustomDisplayRoleRules.GetReadableTextColor(role.ColorHex),
                    AssignedMemberCount = _dbContext.WorkspaceMemberships.Count(membership =>
                        membership.WorkspaceId == selectedWorkspaceId &&
                        membership.CustomDisplayRoleId == role.Id)
                })
                .ToList();

            var members = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Include(membership => membership.User)
                .Include(membership => membership.CustomDisplayRole)
                .Where(membership => membership.WorkspaceId == selectedWorkspaceId)
                .OrderBy(membership => membership.User.Username)
                .Select(membership => new CustomDisplayRoleMemberViewModel
                {
                    MembershipId = membership.Id,
                    Username = membership.User.Username,
                    BuiltInRole = membership.Role,
                    CustomDisplayRoleId = membership.CustomDisplayRoleId,
                    CustomDisplayRoleName = membership.CustomDisplayRole == null
                        ? string.Empty
                        : membership.CustomDisplayRole.Name,
                    CustomDisplayRoleColorHex = membership.CustomDisplayRole == null
                        ? string.Empty
                        : membership.CustomDisplayRole.ColorHex,
                    CustomDisplayRoleTextColorHex = membership.CustomDisplayRole == null
                        ? string.Empty
                        : CustomDisplayRoleRules.GetReadableTextColor(membership.CustomDisplayRole.ColorHex)
                })
                .ToList();

            return new CustomDisplayRolesViewModel
            {
                WorkspaceId = selectedWorkspaceId,
                WorkspaceName = workspaceSelectionContext.SelectedWorkspace.Name,
                SelectedWorkspaceRole = workspaceSelectionContext.SelectedWorkspaceRole,
                CustomRoles = customRoles,
                Members = members
            };
        }
    }
}
