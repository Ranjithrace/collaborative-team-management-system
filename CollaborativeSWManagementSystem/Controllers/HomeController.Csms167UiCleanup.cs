using CollaborativeSWManagementSystem.Data.Entities;
using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Models.ViewModels;
using DbWorkspaceMembership = CollaborativeSWManagementSystem.Data.Entities.WorkspaceMembership;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Controllers
{
    public partial class HomeController
    {
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitWorkspaceAccessRequestByName(WorkspaceAccessRequestViewModel model)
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
            SetSelectedWorkspaceRoleForLayout(workspaceSelectionContext.SelectedWorkspaceRole);

            var submittedWorkspaceName = model.WorkspaceName ?? string.Empty;
            var trimmedWorkspaceName = submittedWorkspaceName.Trim();

            if (string.IsNullOrWhiteSpace(trimmedWorkspaceName))
            {
                ViewData["WorkspaceAccessRequestValidationMessage"] =
                    "Enter the workspace name.";

                model.WorkspaceName = submittedWorkspaceName;

                return View(
                    "WorkspaceAccessRequest",
                    BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value));
            }

            var normalizedSubmittedName = InputValidationRules.NormalizeTextForComparison(trimmedWorkspaceName);

            var matchingWorkspace = _dbContext.Workspaces
                .AsNoTracking()
                .Select(workspace => new
                {
                    workspace.Id,
                    workspace.Name
                })
                .ToList()
                .FirstOrDefault(workspace =>
                    InputValidationRules.NormalizeTextForComparison(workspace.Name) == normalizedSubmittedName);

            if (matchingWorkspace is null)
            {
                ViewData["WorkspaceAccessRequestValidationMessage"] =
                    "No requestable workspace was found with that name. Check the workspace name and try again.";

                var viewModel = BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value);
                viewModel.WorkspaceName = submittedWorkspaceName;

                return View("WorkspaceAccessRequest", viewModel);
            }

            var selectedWorkspaceId = matchingWorkspace.Id;

            var activeMembershipExists = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Any(membership =>
                    membership.UserId == authenticatedUserId.Value &&
                    membership.WorkspaceId == selectedWorkspaceId);

            if (activeMembershipExists)
            {
                ViewData["WorkspaceAccessRequestValidationMessage"] =
                    "You are already a member of this workspace.";

                var viewModel = BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value);
                viewModel.WorkspaceName = submittedWorkspaceName;

                return View("WorkspaceAccessRequest", viewModel);
            }

            var pendingRequestExists = _dbContext.WorkspaceAccessRequests
                .AsNoTracking()
                .Any(request =>
                    request.UserId == authenticatedUserId.Value &&
                    request.WorkspaceId == selectedWorkspaceId &&
                    request.Status == WorkspaceAccessRequestStatus.Pending);

            if (pendingRequestExists)
            {
                ViewData["WorkspaceAccessRequestValidationMessage"] =
                    "A pending join request already exists for this workspace.";

                var viewModel = BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value);
                viewModel.WorkspaceName = submittedWorkspaceName;

                return View("WorkspaceAccessRequest", viewModel);
            }

            _dbContext.WorkspaceAccessRequests.Add(new WorkspaceAccessRequest
            {
                UserId = authenticatedUserId.Value,
                WorkspaceId = selectedWorkspaceId,
                Status = WorkspaceAccessRequestStatus.Pending,
                RequestedAt = DateTimeOffset.UtcNow
            });

            _dbContext.SaveChanges();

            TempData["WorkspaceAccessRequestStatusMessage"] =
                $"Join request submitted for '{matchingWorkspace.Name}'. Status: Pending.";

            return RedirectToAction(nameof(WorkspaceAccessRequest));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddWorkspaceMemberByUsername(string username, WorkspaceRole? workspaceRole)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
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
            var submittedUsername = username ?? string.Empty;
            var trimmedUsername = submittedUsername.Trim();

            if (string.IsNullOrWhiteSpace(trimmedUsername))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Enter the username of the user to add.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (!ModelState.IsValid ||
                workspaceRole is null ||
                !Enum.IsDefined(typeof(WorkspaceRole), workspaceRole.Value))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Please select a valid workspace role.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (!CanAssignWorkspaceRole(workspaceSelectionContext.SelectedWorkspaceRole, workspaceRole.Value))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Only workspace Owners can add users as Owner or Admin.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            var user = _dbContext.Users
                .AsNoTracking()
                .FirstOrDefault(item => EF.Functions.Collate(item.Username, "NOCASE") == trimmedUsername);

            if (user is null)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "User was not found. Enter an exact existing username.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            var membershipExists = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Any(membership =>
                    membership.UserId == user.Id &&
                    membership.WorkspaceId == selectedWorkspaceId);

            if (membershipExists)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "This user is already a member of the selected workspace.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            _dbContext.WorkspaceMemberships.Add(new DbWorkspaceMembership
            {
                UserId = user.Id,
                WorkspaceId = selectedWorkspaceId,
                Role = workspaceRole.Value
            });

            var pendingAccessRequestsToResolve = _dbContext.WorkspaceAccessRequests
                .Where(request =>
                    request.UserId == user.Id &&
                    request.WorkspaceId == selectedWorkspaceId &&
                    request.Status == WorkspaceAccessRequestStatus.Pending)
                .ToList();

            foreach (var request in pendingAccessRequestsToResolve)
            {
                request.Status = WorkspaceAccessRequestStatus.Approved;
            }

            _dbContext.SaveChanges();

            TempData["WorkspaceMembershipManagementStatusMessage"] =
                pendingAccessRequestsToResolve.Any()
                    ? "User was added to the selected workspace and the pending join request was resolved."
                    : "User was added to the selected workspace.";

            return RedirectToAction(nameof(AdminMembershipManagement));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUserFromAdministration(AdminCreateUserViewModel adminCreateUser)
        {
            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();
            var selectedWorkspace = workspaceSelectionContext.SelectedWorkspace;
            var selectedWorkspaceRole = workspaceSelectionContext.SelectedWorkspaceRole;

            if (selectedWorkspace is null || selectedWorkspaceRole is not (WorkspaceRole.Owner or WorkspaceRole.Admin))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] = AdminCreateUserAccessDeniedMessage;

                return RedirectToAction(nameof(Index));
            }

            var submittedUsername = adminCreateUser.Username?.Trim() ?? string.Empty;
            var submittedPassword = adminCreateUser.InitialPassword ?? string.Empty;
            var submittedRole = adminCreateUser.WorkspaceRole;

            string? validationMessage = null;

            if (string.IsNullOrWhiteSpace(submittedUsername))
            {
                validationMessage = "Username is required.";
            }
            else if (string.IsNullOrWhiteSpace(submittedPassword))
            {
                validationMessage = "Initial password is required.";
            }
            else if (!PasswordRequirements.IsValid(submittedPassword))
            {
                validationMessage = string.Join(" ", PasswordRequirements.Validate(submittedPassword));
            }
            else if (submittedRole is null)
            {
                validationMessage = "Workspace role must be selected.";
            }
            else if (!Enum.IsDefined(typeof(WorkspaceRole), submittedRole.Value))
            {
                validationMessage = "Please select a valid workspace role.";
            }
            else if (!CanAssignWorkspaceRole(selectedWorkspaceRole, submittedRole.Value))
            {
                validationMessage = "Only workspace Owners can create users as Owner or Admin.";
            }
            else
            {
                var duplicateUsernameExists = _dbContext.Users
                    .AsNoTracking()
                    .Any(user => EF.Functions.Collate(user.Username, "NOCASE") == submittedUsername);

                if (duplicateUsernameExists)
                {
                    validationMessage = "Username is already in use.";
                }
            }

            if (validationMessage is not null)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] = validationMessage;
                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            using var transaction = _dbContext.Database.BeginTransaction();

            try
            {
                var newUser = new User
                {
                    Username = submittedUsername,
                    PasswordHash = _passwordHashService.HashPassword(submittedPassword),
                    Role = LegacyGlobalRoleCompatibility.DefaultNewUserRole,
                    RequiresPasswordChange = true
                };

                _dbContext.Users.Add(newUser);
                _dbContext.SaveChanges();

                _dbContext.WorkspaceMemberships.Add(new DbWorkspaceMembership
                {
                    UserId = newUser.Id,
                    WorkspaceId = selectedWorkspace.Id,
                    Role = submittedRole.Value
                });

                _dbContext.SaveChanges();
                transaction.Commit();

                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    $"User '{submittedUsername}' was created and added to the selected workspace. The user must change the temporary password on next login.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }
            catch
            {
                transaction.Rollback();

                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "User could not be created and was not added to the workspace. Please try again.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }
        }
    }
}
