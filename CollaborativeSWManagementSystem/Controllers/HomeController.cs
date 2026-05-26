using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Models.Auth;
using CollaborativeSWManagementSystem.Models.ViewModels;
using CollaborativeSWManagementSystem.Services;
using DbUser = CollaborativeSWManagementSystem.Data.Entities.User;
using DbWorkspaceMembership = CollaborativeSWManagementSystem.Data.Entities.WorkspaceMembership;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace CollaborativeSWManagementSystem.Controllers
{
    public partial class HomeController : Controller
    {
        private const int InitialMessagePageSize = 10;
        private const int MaxMessageLength = MessageConstraints.MaxMessageLength;
        private const int MaxChannelNameLength = ChannelConstraints.MaxChannelNameLength;
        private const int MaxWorkspaceNameLength = WorkspaceConstraints.MaxWorkspaceNameLength;
        private const string PendingReturnUrlSessionKey = "PendingReturnUrl";
        private const string SelectedWorkspaceIdSessionKey = "SelectedWorkspaceId";

        private const string ChannelManagementAccessDeniedMessage =
            "You do not have permission to manage channels in the selected workspace. Only workspace Owners and Admins can create, rename, or delete channels.";

        private const string AdminCreateUserAccessDeniedMessage =
            "You do not have permission to create users in the selected workspace.";

        private const string WorkspaceMemberManagementAccessDeniedMessage =
            "You do not have permission to manage workspace members in the selected workspace. Only workspace Owners and Admins can manage workspace members.";

        private const string WorkspaceAccessRequestManagementAccessDeniedMessage =
            "You do not have permission to manage workspace access requests in the selected workspace. Only workspace Owners and Admins can approve or reject workspace access requests.";

        private const string WorkspaceRenameAccessDeniedMessage =
            "You do not have permission to rename the selected workspace. Only workspace Owners and Admins can rename a workspace.";

        private const string WorkspaceDeleteAccessDeniedMessage =
            "You do not have permission to delete the selected workspace. Only workspace Owners can delete a workspace.";

        private readonly ILogger<HomeController> _logger;
        private readonly IWorkspaceService _workspaceService;
        private readonly IMessageService _messageService;
        private readonly IFileAttachmentService _fileAttachmentService;
        private readonly IAuthenticationService _authenticationService;
        private readonly IUserSessionService _userSessionService;
        private readonly ApplicationDbContext _dbContext;
        private readonly IPasswordHashService _passwordHashService;

        public HomeController(
          ILogger<HomeController> logger,
          IWorkspaceService workspaceService,
          IMessageService messageService,
          IFileAttachmentService fileAttachmentService,
          IAuthenticationService authenticationService,
          IUserSessionService userSessionService,
          IPasswordHashService passwordHashService,
          ApplicationDbContext dbContext)
        {
            _logger = logger;
            _workspaceService = workspaceService;
            _messageService = messageService;
            _fileAttachmentService = fileAttachmentService;
            _authenticationService = authenticationService;
            _userSessionService = userSessionService;
            _passwordHashService = passwordHashService;
            _dbContext = dbContext;
        }

        public IActionResult Index(int? channelId)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
            }

            var viewModel = BuildIndexViewModel(channelId);

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                HttpContext.Session.SetString(PendingReturnUrlSessionKey, returnUrl);
            }

            var viewModel = new LoginViewModel();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            var username = model.Username?.Trim() ?? string.Empty;
            var password = model.Password ?? string.Empty;

            var authenticatedUser = _authenticationService.Authenticate(username, password);

            if (authenticatedUser is null)
            {
                ViewData["LoginValidationMessage"] = "Invalid username or password.";

                model.Username = username;
                model.Password = string.Empty;

                return View(model);
            }

            _userSessionService.SetAuthenticatedUser(HttpContext, new AuthenticatedUserSession
            {
                UserId = authenticatedUser.Id,
                Username = authenticatedUser.Username,
                RequiresPasswordChange = authenticatedUser.RequiresPasswordChange
            });

            HttpContext.Session.Remove(SelectedWorkspaceIdSessionKey);

            if (authenticatedUser.RequiresPasswordChange)
            {
                TempData["PasswordManagementStatusMessage"] =
                    "You must change your temporary password before continuing.";

                return RedirectToAction(nameof(ChangePassword));
            }

            var pendingReturnUrl = HttpContext.Session.GetString(PendingReturnUrlSessionKey);

            if (!string.IsNullOrWhiteSpace(pendingReturnUrl) && Url.IsLocalUrl(pendingReturnUrl))
            {
                HttpContext.Session.Remove(PendingReturnUrlSessionKey);
                return Redirect(pendingReturnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _userSessionService.ClearAuthenticatedUser(HttpContext);
            HttpContext.Session.Remove(SelectedWorkspaceIdSessionKey);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateWorkspace(string workspaceName)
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

            var submittedWorkspaceName = workspaceName ?? string.Empty;
            var trimmedWorkspaceName = submittedWorkspaceName.Trim();

            TempData["CreateWorkspaceName"] = submittedWorkspaceName;

            if (string.IsNullOrWhiteSpace(trimmedWorkspaceName))
            {
                TempData["CreateWorkspaceValidationMessage"] = "Workspace name is required.";
                return RedirectToAction(nameof(Index));
            }

            if (trimmedWorkspaceName.Length > MaxWorkspaceNameLength)
            {
                TempData["CreateWorkspaceValidationMessage"] =
                    $"Workspace name must be {MaxWorkspaceNameLength} characters or fewer.";

                return RedirectToAction(nameof(Index));
            }

            var normalizedSubmittedName = InputValidationRules.NormalizeTextForComparison(trimmedWorkspaceName);

            var existingWorkspaceNames = _dbContext.Workspaces
                .AsNoTracking()
                .Select(workspace => workspace.Name)
                .ToList();

            var duplicateWorkspaceExists = existingWorkspaceNames
                .Any(existingWorkspaceName =>
                    InputValidationRules.NormalizeTextForComparison(existingWorkspaceName) == normalizedSubmittedName);

            if (duplicateWorkspaceExists)
            {
                TempData["CreateWorkspaceValidationMessage"] = "Workspace name already exists.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var createdWorkspace = _workspaceService.CreateWorkspaceForUser(
                    authenticatedUserId.Value,
                    trimmedWorkspaceName);

                HttpContext.Session.SetInt32(SelectedWorkspaceIdSessionKey, createdWorkspace.Id);

                TempData.Remove("CreateWorkspaceName");

                TempData["CreateWorkspaceSuccessMessage"] =
                    $"Workspace '{createdWorkspace.Name}' was created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["CreateWorkspaceFailureMessage"] =
                    "Workspace could not be created. Please try again.";

                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SwitchWorkspace(int selectedWorkspaceId)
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

            var isMember = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Any(membership =>
                    membership.UserId == authenticatedUserId.Value &&
                    membership.WorkspaceId == selectedWorkspaceId);

            if (!isMember)
            {
                TempData["SwitchWorkspaceFailureMessage"] =
                    "Workspace could not be switched because it is not available to your account.";

                return RedirectToAction(nameof(Index));
            }

            HttpContext.Session.SetInt32(SelectedWorkspaceIdSessionKey, selectedWorkspaceId);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RenameWorkspace(string workspaceName, int? currentChannelId)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();
            var selectedWorkspace = workspaceSelectionContext.SelectedWorkspace;

            if (selectedWorkspace is null)
            {
                TempData["WorkspaceManagementStatusMessage"] =
                    "A selected workspace is required before a workspace can be renamed.";

                return RedirectToAction(nameof(Index));
            }

            if (!WorkspacePermissionRules.CanRenameWorkspace(workspaceSelectionContext.SelectedWorkspaceRole))
            {
                TempData["WorkspaceManagementStatusMessage"] = WorkspaceRenameAccessDeniedMessage;

                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }

            var submittedWorkspaceName = workspaceName ?? string.Empty;
            var trimmedWorkspaceName = submittedWorkspaceName.Trim();

            TempData["RenameWorkspaceName"] = submittedWorkspaceName;

            if (string.IsNullOrWhiteSpace(trimmedWorkspaceName))
            {
                TempData["RenameWorkspaceValidationMessage"] = "Workspace name is required.";
                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }

            if (trimmedWorkspaceName.Length > MaxWorkspaceNameLength)
            {
                TempData["RenameWorkspaceValidationMessage"] =
                    $"Workspace name must be {MaxWorkspaceNameLength} characters or fewer.";

                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }

            var normalizedSubmittedName = InputValidationRules.NormalizeTextForComparison(trimmedWorkspaceName);

            var existingWorkspaceNames = _dbContext.Workspaces
                .AsNoTracking()
                .Where(workspace => workspace.Id != selectedWorkspace.Id)
                .Select(workspace => workspace.Name)
                .ToList();

            var duplicateWorkspaceExists = existingWorkspaceNames
                .Any(workspaceName =>
                    InputValidationRules.NormalizeTextForComparison(workspaceName) == normalizedSubmittedName);

            if (duplicateWorkspaceExists)
            {
                TempData["RenameWorkspaceValidationMessage"] = "Workspace name already exists.";
                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }

            try
            {
                var renamedWorkspace = _workspaceService.RenameWorkspace(selectedWorkspace.Id, trimmedWorkspaceName);

                HttpContext.Session.SetInt32(SelectedWorkspaceIdSessionKey, renamedWorkspace.Id);
                TempData.Remove("RenameWorkspaceName");

                TempData["WorkspaceManagementStatusMessage"] =
                    $"Workspace '{renamedWorkspace.Name}' was renamed successfully.";

                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }
            catch
            {
                TempData["RenameWorkspaceValidationMessage"] =
                    "Workspace could not be renamed. Please try again.";

                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteWorkspace()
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
            var selectedWorkspace = workspaceSelectionContext.SelectedWorkspace;

            if (selectedWorkspace is null)
            {
                TempData["WorkspaceManagementStatusMessage"] =
                    "A selected workspace is required before a workspace can be deleted.";

                return RedirectToAction(nameof(Index));
            }

            if (!WorkspacePermissionRules.CanDeleteWorkspace(workspaceSelectionContext.SelectedWorkspaceRole))
            {
                TempData["WorkspaceManagementStatusMessage"] = WorkspaceDeleteAccessDeniedMessage;

                return RedirectToAction(nameof(Index));
            }

            var deletedWorkspaceName = selectedWorkspace.Name;
            var deletedWorkspaceId = selectedWorkspace.Id;

            try
            {
                _workspaceService.DeleteWorkspace(deletedWorkspaceId);

                var fallbackWorkspaceId = _dbContext.WorkspaceMemberships
                    .AsNoTracking()
                    .Where(membership => membership.UserId == authenticatedUserId.Value)
                    .OrderBy(membership => membership.WorkspaceId)
                    .Select(membership => (int?)membership.WorkspaceId)
                    .FirstOrDefault();

                if (fallbackWorkspaceId is null)
                {
                    HttpContext.Session.Remove(SelectedWorkspaceIdSessionKey);

                    TempData["WorkspaceManagementStatusMessage"] =
                        $"Workspace '{deletedWorkspaceName}' was deleted. You are not a member of any remaining workspace.";

                    return RedirectToAction(nameof(Index));
                }

                HttpContext.Session.SetInt32(SelectedWorkspaceIdSessionKey, fallbackWorkspaceId.Value);

                TempData["WorkspaceManagementStatusMessage"] =
                    $"Workspace '{deletedWorkspaceName}' was deleted successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["WorkspaceManagementStatusMessage"] =
                    "Workspace could not be deleted. Please try again.";

                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult LoadOlderMessages(int channelId, int loadedCount, int take = InitialMessagePageSize)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();

            if (workspaceSelectionContext.SelectedWorkspace is null)
            {
                return Json(new
                {
                    messages = Array.Empty<object>(),
                    loadedCount,
                    hasOlderMessages = false
                });
            }

            var result = _messageService.GetOlderMessages(
                workspaceSelectionContext.SelectedWorkspace.Id,
                channelId,
                loadedCount,
                take);

            ApplyMessageActionPermissions(
                result.Messages,
                workspaceSelectionContext.SelectedWorkspaceRole);

            var payload = result.Messages.Select(message => new
            {
                id = message.Id,
                workspaceId = message.WorkspaceId,
                channelId = message.ChannelId,
                author = message.Author,
                rank = message.Rank.ToString(),
                hasCustomDisplayRole = message.HasCustomDisplayRole,
                customDisplayRoleName = message.CustomDisplayRoleName,
                customDisplayRoleColorHex = message.CustomDisplayRoleColorHex,
                customDisplayRoleTextColor = message.CustomDisplayRoleTextColor,
                content = message.Content,
                createdAtIso = message.CreatedAt.ToString("o"),
                createdAtDisplay = message.CreatedAt.ToLocalTime().ToString("dd MMM yyyy HH:mm"),
                editedAtIso = message.EditedAt?.ToString("o"),
                editedAtDisplay = message.EditedAt?.ToLocalTime().ToString("dd MMM yyyy HH:mm"),
                canEdit = message.CanEdit,
                canDelete = message.CanDelete,
                attachments = message.Attachments.Select(attachment => new
                {
                    id = attachment.Id,
                    originalFileName = attachment.OriginalFileName,
                    fileSizeBytes = attachment.FileSizeBytes,
                    contentType = attachment.ContentType,
                    uploadedBy = attachment.UploadedBy,
                    uploadedAt = attachment.UploadedAt.ToString("o"),
                    isImage = attachment.IsImage
                })});

            return Json(new
            {
                messages = payload,
                loadedCount = result.LoadedCount,
                hasOlderMessages = result.HasOlderMessages
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult WorkspaceAccessRequest()
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();
            SetSelectedWorkspaceRoleForLayout(workspaceSelectionContext.SelectedWorkspaceRole);

            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);
            var authenticatedUserId = authenticatedUser is null
                ? null
                : ResolveAuthenticatedUserId(authenticatedUser);

            if (authenticatedUserId is null)
            {
                return View(new WorkspaceAccessRequestViewModel());
            }

            var viewModel = BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitWorkspaceAccessRequest(WorkspaceAccessRequestViewModel model)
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

            if (model.SelectedWorkspaceId is null || model.SelectedWorkspaceId.Value <= 0)
            {
                ViewData["WorkspaceAccessRequestValidationMessage"] = "Please select a workspace.";

                return View(
                    "WorkspaceAccessRequest",
                    BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value));
            }

            var selectedWorkspaceId = model.SelectedWorkspaceId.Value;

            var workspaceExists = _dbContext.Workspaces
                .AsNoTracking()
                .Any(workspace => workspace.Id == selectedWorkspaceId);

            if (!workspaceExists)
            {
                ViewData["WorkspaceAccessRequestValidationMessage"] = "The selected workspace is not available.";

                return View(
                    "WorkspaceAccessRequest",
                    BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value));
            }

            var alreadyMember = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Any(membership =>
                    membership.UserId == authenticatedUserId.Value &&
                    membership.WorkspaceId == selectedWorkspaceId);

            if (alreadyMember)
            {
                ViewData["WorkspaceAccessRequestValidationMessage"] = "You are already a member of the selected workspace.";

                return View(
                    "WorkspaceAccessRequest",
                    BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value));
            }

            var activeMembershipExists = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Any(membership =>
                    membership.UserId == authenticatedUserId.Value &&
                    membership.WorkspaceId == selectedWorkspaceId);

            if (activeMembershipExists)
            {
                ViewData["WorkspaceAccessRequestValidationMessage"] =
                    "You are already a member of the selected workspace.";

                return View(
                    "WorkspaceAccessRequest",
                    BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value, selectedWorkspaceId));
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
                    "A pending access request already exists for the selected workspace.";

                return View(
                    "WorkspaceAccessRequest",
                    BuildWorkspaceAccessRequestViewModel(authenticatedUserId.Value, selectedWorkspaceId));
            }

            var accessRequest = new Data.Entities.WorkspaceAccessRequest
            {
                UserId = authenticatedUserId.Value,
                WorkspaceId = selectedWorkspaceId,
                Status = WorkspaceAccessRequestStatus.Pending,
                RequestedAt = DateTimeOffset.UtcNow
            };

            _dbContext.WorkspaceAccessRequests.Add(accessRequest);
            _dbContext.SaveChanges();

            TempData["WorkspaceAccessRequestStatusMessage"] =
                "Workspace access request submitted. Status: Pending.";

            return RedirectToAction(nameof(WorkspaceAccessRequest));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendMessage(HomeIndexViewModel model)
        {
            var channelId = model.SendMessage.ChannelId;

            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);

            if (authenticatedUser is null || string.IsNullOrWhiteSpace(authenticatedUser.Username))
            {
                return RedirectToAction(nameof(Index), new { channelId });
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();
            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace?.Id;

            if (selectedWorkspaceId is null)
            {
                PopulateIndexViewModel(
                    model,
                    channelId,
                    InitialMessagePageSize,
                    InitialMessagePageSize);

                ModelState.AddModelError(
                    $"{nameof(model.SendMessage)}.{nameof(model.SendMessage.Message)}",
                    "Message could not be saved because no workspace is selected.");

                return View("Index", model);
            }

            var message = model.SendMessage.Message ?? string.Empty;

            if (message.Length > MaxMessageLength)
            {
                ModelState.AddModelError(
                    $"{nameof(model.SendMessage)}.{nameof(model.SendMessage.Message)}",
                    $"Message exceeds the maximum allowed length of {MaxMessageLength} characters.");
            }

            if (!ModelState.IsValid)
            {
                var pageSize = model.PageSize > 0 ? model.PageSize : InitialMessagePageSize;
                var loadedCount = model.LoadedMessageCount > 0
                    ? model.LoadedMessageCount
                    : pageSize;

                PopulateIndexViewModel(model, channelId, loadedCount, pageSize);
                model.SendMessage.Message = message;

                return View("Index", model);
            }

            var messageWasSaved = _messageService.AddMessage(
                selectedWorkspaceId.Value,
                channelId,
                message,
                authenticatedUser.Username);

            if (!messageWasSaved)
            {
                var pageSize = model.PageSize > 0 ? model.PageSize : InitialMessagePageSize;
                var loadedCount = model.LoadedMessageCount > 0
                    ? model.LoadedMessageCount
                    : pageSize;

                PopulateIndexViewModel(model, channelId, loadedCount, pageSize);
                model.SendMessage.Message = message;

                ModelState.AddModelError(
                    $"{nameof(model.SendMessage)}.{nameof(model.SendMessage.Message)}",
                    "Message could not be saved.");

                return View("Index", model);
            }

            return RedirectToAction("Index", new { channelId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditMessage(int messageId, int channelId, string messageContent)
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

            if (workspaceSelectionContext.SelectedWorkspace is null)
            {
                TempData["MessageManagementStatusMessage"] =
                    "A selected workspace is required before messages can be edited.";

                return RedirectToAction(nameof(Index), new { channelId });
            }

            var trimmedMessage = messageContent?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(trimmedMessage))
            {
                TempData["MessageManagementStatusMessage"] =
                    "Edited message content is required.";

                return RedirectToAction(nameof(Index), new { channelId });
            }

            if (trimmedMessage.Length > MaxMessageLength)
            {
                TempData["MessageManagementStatusMessage"] =
                    $"Message cannot exceed {MaxMessageLength} characters.";

                return RedirectToAction(nameof(Index), new { channelId });
            }

            var result = _messageService.EditMessage(
                 workspaceSelectionContext.SelectedWorkspace.Id,
                 channelId,
                 messageId,
                 authenticatedUserId.Value,
                 trimmedMessage);

            TempData["MessageManagementStatusMessage"] = result.Message;

            return RedirectToAction(nameof(Index), new { channelId = result.ChannelId ?? channelId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteMessage(int messageId, int channelId)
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

            if (workspaceSelectionContext.SelectedWorkspace is null)
            {
                TempData["MessageManagementStatusMessage"] =
                    "A selected workspace is required before messages can be deleted.";

                return RedirectToAction(nameof(Index), new { channelId });
            }

            var result = _messageService.DeleteMessage(
                workspaceSelectionContext.SelectedWorkspace.Id,
                channelId,
                messageId,
                authenticatedUserId.Value);

            TempData["MessageManagementStatusMessage"] = result.Message;

            return RedirectToAction(nameof(Index), new { channelId = result.ChannelId ?? channelId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateChannel(string channelName, int? currentChannelId)
        {
            if (!CanManageChannelsInSelectedWorkspace())
            {
                SetChannelManagementAccessDeniedFeedbackForAuthenticatedUser();

                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();
            var selectedWorkspace = workspaceSelectionContext.SelectedWorkspace;

            if (selectedWorkspace is null)
            {
                var viewModel = BuildIndexViewModel(currentChannelId);

                ViewData["CreateChannelValidationMessage"] = "A workspace is required before a channel can be created.";
                ViewData["ShowCreateChannelForm"] = true;
                ViewData["CreateChannelName"] = channelName ?? string.Empty;

                return View("Index", viewModel);
            }

            if (string.IsNullOrWhiteSpace(channelName))
            {
                var viewModel = BuildIndexViewModel(currentChannelId);

                ViewData["CreateChannelValidationMessage"] = "Channel name is required.";
                ViewData["ShowCreateChannelForm"] = true;
                ViewData["CreateChannelName"] = channelName ?? string.Empty;

                return View("Index", viewModel);
            }

            var trimmedChannelName = channelName.Trim();

            if (trimmedChannelName.Length > MaxChannelNameLength)
            {
                var viewModel = BuildIndexViewModel(currentChannelId);

                ViewData["CreateChannelValidationMessage"] =
                    $"Channel name cannot exceed {MaxChannelNameLength} characters.";
                ViewData["ShowCreateChannelForm"] = true;
                ViewData["CreateChannelName"] = channelName ?? string.Empty;

                return View("Index", viewModel);
            }

            var normalizedSubmittedName = NormalizeChannelNameForComparison(trimmedChannelName);

            var duplicateChannelExists = selectedWorkspace.Channels.Any(existingChannel =>
                NormalizeChannelNameForComparison(existingChannel.Name) == normalizedSubmittedName);

            if (duplicateChannelExists)
            {
                var viewModel = BuildIndexViewModel(currentChannelId);

                ViewData["CreateChannelValidationMessage"] = "Channel name already exists.";
                ViewData["ShowCreateChannelForm"] = true;
                ViewData["CreateChannelName"] = channelName ?? string.Empty;

                return View("Index", viewModel);
            }

            var newChannel = _workspaceService.AddChannel(selectedWorkspace.Id, trimmedChannelName);

            return RedirectToAction("Index", new { channelId = newChannel.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUser(HomeIndexViewModel model, int? currentChannelId)
        {
            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();
            var selectedWorkspace = workspaceSelectionContext.SelectedWorkspace;
            var selectedWorkspaceRole = workspaceSelectionContext.SelectedWorkspaceRole;

            if (selectedWorkspace is null || selectedWorkspaceRole is not (WorkspaceRole.Owner or WorkspaceRole.Admin))
            {
                TempData["AdminCreateUserAccessDeniedMessage"] = AdminCreateUserAccessDeniedMessage;

                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }

            var submittedUsername = model.AdminCreateUser.Username?.Trim() ?? string.Empty;
            var submittedPassword = model.AdminCreateUser.InitialPassword ?? string.Empty;
            var submittedRole = model.AdminCreateUser.WorkspaceRole;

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
                var viewModel = BuildIndexViewModel(currentChannelId);

                viewModel.AdminCreateUser.Username = submittedUsername;
                viewModel.AdminCreateUser.InitialPassword = string.Empty;
                viewModel.AdminCreateUser.WorkspaceRole = submittedRole;

                ViewData["ShowAdminCreateUserForm"] = true;
                ViewData["AdminCreateUserValidationMessage"] = validationMessage;

                return View("Index", viewModel);
            }

            using var transaction = _dbContext.Database.BeginTransaction();

            try
            {
                var passwordHash = _passwordHashService.HashPassword(submittedPassword);

                var newUser = new DbUser
                {
                    Username = submittedUsername,
                    PasswordHash = passwordHash,
                    Role = "Member",
                    RequiresPasswordChange = true
                };

                _dbContext.Users.Add(newUser);
                _dbContext.SaveChanges();

                var membership = new DbWorkspaceMembership
                {
                    UserId = newUser.Id,
                    WorkspaceId = selectedWorkspace.Id,
                    Role = submittedRole.Value
                };

                _dbContext.WorkspaceMemberships.Add(membership);
                _dbContext.SaveChanges();

                transaction.Commit();

                TempData["AdminCreateUserSuccessMessage"] =
                    $"User '{submittedUsername}' was created and added to the selected workspace.";

                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }
            catch
            {
                transaction.Rollback();

                var viewModel = BuildIndexViewModel(currentChannelId);

                viewModel.AdminCreateUser.Username = submittedUsername;
                viewModel.AdminCreateUser.InitialPassword = string.Empty;
                viewModel.AdminCreateUser.WorkspaceRole = submittedRole;

                ViewData["ShowAdminCreateUserForm"] = true;
                ViewData["AdminCreateUserValidationMessage"] =
                    "User could not be created and was not added to the workspace. Please try again.";

                return View("Index", viewModel);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RenameChannel(int channelId, string channelName)
        {
            if (!CanManageChannelsInSelectedWorkspace())
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new
                    {
                        success = false,
                        message = _userSessionService.IsAuthenticated(HttpContext)
                            ? ChannelManagementAccessDeniedMessage
                            : string.Empty
                    });
                }

                SetChannelManagementAccessDeniedFeedbackForAuthenticatedUser();

                return RedirectToAction(nameof(Index), new { channelId });
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();
            var workspace = workspaceSelectionContext.SelectedWorkspace;

            if (workspace is null)
            {
                return RedirectToAction("Index");
            }

            var selectedChannel = workspace.Channels
                .FirstOrDefault(channel => channel.Id == channelId);

            if (selectedChannel is null)
            {
                return RedirectToAction("Index");
            }

            var trimmedChannelName = channelName?.Trim() ?? string.Empty;
            var normalizedSubmittedName = NormalizeChannelNameForComparison(trimmedChannelName);

            var duplicateChannelExists = workspace.Channels.Any(existingChannel =>
                existingChannel.Id != channelId &&
                NormalizeChannelNameForComparison(existingChannel.Name) == normalizedSubmittedName);

            string? validationMessage = null;

            if (string.IsNullOrWhiteSpace(trimmedChannelName))
            {
                validationMessage = "Channel name is required.";
            }
            else if (trimmedChannelName.Length > MaxChannelNameLength)
            {
                validationMessage = $"Channel name cannot exceed {MaxChannelNameLength} characters.";
            }
            else if (duplicateChannelExists)
            {
                validationMessage = "Channel name already exists.";
            }

            if (validationMessage is not null)
            {
                var viewModel = BuildIndexViewModel(channelId);

                ViewData["ShowRenameChannelForm"] = true;
                ViewData["RenameChannelName"] = channelName ?? string.Empty;
                ViewData["RenameChannelValidationMessage"] = validationMessage;

                return View("Index", viewModel);
            }

            Channel renamedChannel;

            try
            {
                renamedChannel = _workspaceService.RenameChannel(workspace.Id, channelId, trimmedChannelName);
            }
            catch (InvalidOperationException)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new
                    {
                        success = false
                    });
                }

                return RedirectToAction("Index");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new
                {
                    success = true,
                    channelId = renamedChannel.Id,
                    newName = renamedChannel.Name
                });
            }

            return RedirectToAction("Index", new { channelId = renamedChannel.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteChannel(int channelId, int? currentChannelId)
        {
            if (!CanManageChannelsInSelectedWorkspace())
            {
                SetChannelManagementAccessDeniedFeedbackForAuthenticatedUser();

                return RedirectToAction(nameof(Index), new { channelId = currentChannelId ?? channelId });
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();
            var selectedWorkspace = workspaceSelectionContext.SelectedWorkspace;

            if (selectedWorkspace is null)
            {
                return RedirectToAction(nameof(Index));
            }

            var channelToDelete = _dbContext.Channels
                .FirstOrDefault(channel =>
                    channel.Id == channelId &&
                    channel.WorkspaceId == selectedWorkspace.Id);

            if (channelToDelete is null)
            {
                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }

            var shouldKeepCurrentChannel =
                currentChannelId.HasValue &&
                currentChannelId.Value != channelId &&
                _dbContext.Channels
                    .AsNoTracking()
                    .Any(channel =>
                        channel.Id == currentChannelId.Value &&
                        channel.WorkspaceId == selectedWorkspace.Id);

            try
            {
                _dbContext.Channels.Remove(channelToDelete);
                _dbContext.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return RedirectToAction(nameof(Index), new { channelId = currentChannelId ?? channelId });
            }

            if (shouldKeepCurrentChannel)
            {
                return RedirectToAction(nameof(Index), new { channelId = currentChannelId.Value });
            }

            var fallbackChannelId = _dbContext.Channels
                .AsNoTracking()
                .Where(channel => channel.WorkspaceId == selectedWorkspace.Id)
                .OrderBy(channel => channel.Id)
                .Select(channel => (int?)channel.Id)
                .FirstOrDefault();

            if (fallbackChannelId is null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index), new { channelId = fallbackChannelId.Value });
        }

        private HomeIndexViewModel BuildIndexViewModel(int? channelId)
        {
            var viewModel = new HomeIndexViewModel();

            PopulateIndexViewModel(
                viewModel,
                channelId,
                InitialMessagePageSize,
                InitialMessagePageSize);

            return viewModel;
        }
        private WorkspaceAccessRequestViewModel BuildWorkspaceAccessRequestViewModel(
         int authenticatedUserId,
            int? selectedWorkspaceId = null)
        {
            var activeMembershipWorkspaceIds = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Where(membership => membership.UserId == authenticatedUserId)
                .Select(membership => membership.WorkspaceId)
                .ToList();

            var pendingRequests = _dbContext.WorkspaceAccessRequests
                .AsNoTracking()
                .Include(request => request.Workspace)
                .Where(request =>
                    request.UserId == authenticatedUserId &&
                    request.Status == WorkspaceAccessRequestStatus.Pending &&
                    !activeMembershipWorkspaceIds.Contains(request.WorkspaceId))
                .AsEnumerable()
                .OrderByDescending(request => request.RequestedAt)
                .Select(request => new WorkspaceAccessRequestStatusViewModel
                {
                    WorkspaceId = request.WorkspaceId,
                    WorkspaceName = request.Workspace.Name,
                    Status = request.Status,
                    RequestedAt = request.RequestedAt
                })
                .ToList();

            var pendingWorkspaceIds = pendingRequests
                .Select(request => request.WorkspaceId)
                .ToList();

            var requestableWorkspaces = _dbContext.Workspaces
                .AsNoTracking()
                .Where(workspace =>
                    !activeMembershipWorkspaceIds.Contains(workspace.Id) &&
                    !pendingWorkspaceIds.Contains(workspace.Id))
                .OrderBy(workspace => workspace.Name)
                .Select(workspace => new WorkspaceAccessRequestOptionViewModel
                {
                    WorkspaceId = workspace.Id,
                    WorkspaceName = workspace.Name
                })
                .ToList();

            return new WorkspaceAccessRequestViewModel
            {
                SelectedWorkspaceId = selectedWorkspaceId,
                RequestableWorkspaces = requestableWorkspaces,
                PendingRequests = pendingRequests
            };
        }

        private void PopulateIndexViewModel(
          HomeIndexViewModel viewModel,
          int? channelId,
          int loadedCount,
          int pageSize)
        {
            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();
            var workspace = workspaceSelectionContext.SelectedWorkspace ?? new Workspace
            {
                Id = 0,
                Name = "No workspace available"
            };

            var selectedChannel = workspace.Channels
                .FirstOrDefault(channel => channel.Id == channelId)
                ?? workspace.Channels.FirstOrDefault();

            var messageResult = selectedChannel is null || workspace.Id <= 0
                ? new PagedMessagesResult()
                : _messageService.GetLatestMessages(workspace.Id, selectedChannel.Id, loadedCount);

            viewModel.Workspace = workspace;
            viewModel.AvailableWorkspaces = workspaceSelectionContext.AvailableWorkspaces;
            viewModel.SelectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace?.Id;
            viewModel.SelectedWorkspaceRole = workspaceSelectionContext.SelectedWorkspaceRole;
            viewModel.SelectedChannel = selectedChannel;
            viewModel.Messages = messageResult.Messages;

            ApplyMessageActionPermissions(
                viewModel.Messages,
                workspaceSelectionContext.SelectedWorkspaceRole);

            viewModel.LoadedMessageCount = messageResult.LoadedCount;
            viewModel.HasOlderMessages = messageResult.HasOlderMessages;
            viewModel.PageSize = pageSize;
            viewModel.SendMessage.ChannelId = selectedChannel?.Id ?? channelId ?? 0;

            SetSelectedWorkspaceRoleForLayout(workspaceSelectionContext.SelectedWorkspaceRole);
        }
        private void ApplyMessageActionPermissions(
        IEnumerable<CollaborativeSWManagementSystem.Models.Message> messages,
        WorkspaceRole? selectedWorkspaceRole)
        {
            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);
            var authenticatedUserId = authenticatedUser is null
                ? null
                : ResolveAuthenticatedUserId(authenticatedUser);

            var canModerateMessages = selectedWorkspaceRole is WorkspaceRole.Owner or WorkspaceRole.Admin;

            foreach (var message in messages)
            {
                var isAuthor = authenticatedUserId is not null &&
                               message.AuthorUserId == authenticatedUserId.Value;

                message.CanEdit = isAuthor;
                message.CanDelete = isAuthor || canModerateMessages;
            }
        }

        private WorkspaceSelectionContext GetAuthenticatedWorkspaceSelectionContext()
        {
            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);

            if (authenticatedUser is null)
            {
                return new WorkspaceSelectionContext();
            }

            var authenticatedUserId = ResolveAuthenticatedUserId(authenticatedUser);

            if (authenticatedUserId is null)
            {
                return new WorkspaceSelectionContext();
            }

            var selectedWorkspaceId = HttpContext.Session.GetInt32(SelectedWorkspaceIdSessionKey);
            var workspaceSelectionContext = _workspaceService.GetWorkspaceSelectionContextForUser(
                authenticatedUserId.Value,
                selectedWorkspaceId);

            if (workspaceSelectionContext.SelectedWorkspace is null)
            {
                HttpContext.Session.Remove(SelectedWorkspaceIdSessionKey);
            }
            else if (selectedWorkspaceId != workspaceSelectionContext.SelectedWorkspace.Id)
            {
                HttpContext.Session.SetInt32(SelectedWorkspaceIdSessionKey, workspaceSelectionContext.SelectedWorkspace.Id);
            }

            return workspaceSelectionContext;
        }

        private static bool CanManageSelectedWorkspaceMemberships(WorkspaceRole? selectedWorkspaceRole)
        {
            return WorkspacePermissionRules.CanManageWorkspaceMemberships(selectedWorkspaceRole);
        }

        private static bool CanAssignWorkspaceRole(WorkspaceRole? actingWorkspaceRole, WorkspaceRole roleToAssign)
        {
            return WorkspacePermissionRules.CanAssignWorkspaceRole(actingWorkspaceRole, roleToAssign);
        }

        private static bool CanManageExistingWorkspaceMemberRole(
            WorkspaceRole? actingWorkspaceRole,
            WorkspaceRole targetMemberRole)
        {
            return WorkspacePermissionRules.CanManageExistingWorkspaceMemberRole(
                actingWorkspaceRole,
                targetMemberRole);
        }

        private static bool CanUpdateWorkspaceMemberRole(
            WorkspaceRole? actingWorkspaceRole,
            WorkspaceRole currentMemberRole,
            WorkspaceRole requestedRole)
        {
            return WorkspacePermissionRules.CanUpdateWorkspaceMemberRole(
                actingWorkspaceRole,
                currentMemberRole,
                requestedRole);
        }

        private bool WouldLeaveWorkspaceWithoutOwner(int workspaceId, int membershipId)
        {
            return !_dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Any(membership =>
                    membership.WorkspaceId == workspaceId &&
                    membership.Role == WorkspaceRole.Owner &&
                    membership.Id != membershipId);
        }

        [HttpGet]
        public IActionResult AdminMembershipManagement()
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
                    "A selected workspace is required before workspace members can be managed.";

                return RedirectToAction(nameof(Index));
            }

            if (!CanManageSelectedWorkspaceMemberships(workspaceSelectionContext.SelectedWorkspaceRole))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    WorkspaceMemberManagementAccessDeniedMessage;

                return RedirectToAction(nameof(Index));
            }

            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace.Id;

            var members = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Include(membership => membership.User)
                .Where(membership => membership.WorkspaceId == selectedWorkspaceId)
                .OrderBy(membership => membership.User.Username)
                .Select(membership => new AdminMembershipMemberViewModel
                {
                    MembershipId = membership.Id,
                    UserId = membership.UserId,
                    Username = membership.User.Username,
                    Role = membership.Role,
                    RequiresPasswordChange = membership.User.RequiresPasswordChange
                })
                .ToList();

            var currentMemberUserIds = members
                .Select(member => member.UserId)
                .ToList();

            var addableUsers = _dbContext.Users
                .AsNoTracking()
                .Where(user => !currentMemberUserIds.Contains(user.Id))
                .OrderBy(user => user.Username)
                .Select(user => new AddableWorkspaceUserViewModel
                {
                    UserId = user.Id,
                    Username = user.Username
                })
                .ToList();

            var pendingRequests = _dbContext.WorkspaceAccessRequests
                 .AsNoTracking()
                 .Include(request => request.User)
                 .Where(request =>
                     request.WorkspaceId == selectedWorkspaceId &&
                     request.Status == WorkspaceAccessRequestStatus.Pending)
                 .AsEnumerable()
                 .OrderBy(request => request.RequestedAt)
                 .Select(request => new AdminMembershipPendingRequestViewModel
                 {
                     RequestId = request.Id,
                     UserId = request.UserId,
                     Username = request.User.Username,
                     RequestedAt = request.RequestedAt
                 })
                 .ToList();

            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);
            var authenticatedUserId = authenticatedUser is null
                ? 0
                : ResolveAuthenticatedUserId(authenticatedUser) ?? 0;

            var viewModel = new AdminMembershipManagementViewModel
            {
                WorkspaceId = workspaceSelectionContext.SelectedWorkspace.Id,
                WorkspaceName = workspaceSelectionContext.SelectedWorkspace.Name,
                AuthenticatedUserId = authenticatedUserId,
                SelectedWorkspaceRole = workspaceSelectionContext.SelectedWorkspaceRole,
                Members = members,
                PendingRequests = pendingRequests,
                AddableUsers = addableUsers
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddWorkspaceMember(int userId, WorkspaceRole? workspaceRole)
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

            if (userId <= 0)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Please select a user to add.";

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

            var userExists = _dbContext.Users
                .AsNoTracking()
                .Any(user => user.Id == userId);

            if (!CanAssignWorkspaceRole(workspaceSelectionContext.SelectedWorkspaceRole, workspaceRole.Value))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Only workspace Owners can add users as Owner or Admin.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (!userExists)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Selected user was not found.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            var membershipExists = _dbContext.WorkspaceMemberships
                .AsNoTracking()
                .Any(membership =>
                    membership.UserId == userId &&
                    membership.WorkspaceId == selectedWorkspaceId);

            if (membershipExists)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Selected user is already a member of this workspace.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            _dbContext.WorkspaceMemberships.Add(new DbWorkspaceMembership
            {
                UserId = userId,
                WorkspaceId = selectedWorkspaceId,
                Role = workspaceRole.Value
            });

            var pendingAccessRequestsToResolve = _dbContext.WorkspaceAccessRequests
                .Where(request =>
                    request.UserId == userId &&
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
                    ? "User was added to the selected workspace and the pending access request was resolved."
                    : "User was added to the selected workspace.";

            return RedirectToAction(nameof(AdminMembershipManagement));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveWorkspaceMember(int membershipId)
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

            var membership = _dbContext.WorkspaceMemberships
                .FirstOrDefault(membership =>
                    membership.Id == membershipId &&
                    membership.WorkspaceId == selectedWorkspaceId);

            if (membership is null)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Workspace member was not found.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (!CanManageExistingWorkspaceMemberRole(workspaceSelectionContext.SelectedWorkspaceRole, membership.Role))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Only workspace Owners can remove Owner or Admin members.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (membership.Role == WorkspaceRole.Owner &&
                WouldLeaveWorkspaceWithoutOwner(selectedWorkspaceId, membership.Id))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Cannot remove the last Owner of the workspace.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            _dbContext.WorkspaceMemberships.Remove(membership);
            _dbContext.SaveChanges();

            TempData["WorkspaceMembershipManagementStatusMessage"] =
                "Workspace member was removed from the selected workspace.";

            return RedirectToAction(nameof(AdminMembershipManagement));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateWorkspaceMemberRole(int membershipId, WorkspaceRole? workspaceRole)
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

            if (!ModelState.IsValid ||
                workspaceRole is null ||
                !Enum.IsDefined(typeof(WorkspaceRole), workspaceRole.Value))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Please select a valid workspace role.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            var membership = _dbContext.WorkspaceMemberships
                .FirstOrDefault(membership =>
                    membership.Id == membershipId &&
                    membership.WorkspaceId == selectedWorkspaceId);

            if (membership is null)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Workspace member was not found.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (!CanUpdateWorkspaceMemberRole(
                workspaceSelectionContext.SelectedWorkspaceRole,
                membership.Role,
                workspaceRole.Value))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Only workspace Owners can assign or change Owner/Admin-level roles.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (membership.Role == WorkspaceRole.Owner &&
                workspaceRole.Value != WorkspaceRole.Owner &&
                WouldLeaveWorkspaceWithoutOwner(selectedWorkspaceId, membership.Id))
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Cannot demote the last Owner of the workspace.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            membership.Role = workspaceRole.Value;
            _dbContext.SaveChanges();

            TempData["WorkspaceMembershipManagementStatusMessage"] =
                "Workspace member role was updated.";

            return RedirectToAction(nameof(AdminMembershipManagement));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveWorkspaceAccessRequest(int requestId)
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
                    WorkspaceAccessRequestManagementAccessDeniedMessage;

                return RedirectToAction(nameof(Index));
            }

            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace.Id;

            var accessRequest = _dbContext.WorkspaceAccessRequests
                .FirstOrDefault(request =>
                    request.Id == requestId &&
                    request.WorkspaceId == selectedWorkspaceId);

            if (accessRequest is null)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Workspace access request was not found.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (accessRequest.Status != WorkspaceAccessRequestStatus.Pending)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Workspace access request has already been processed.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            var membershipExists = _dbContext.WorkspaceMemberships
                .Any(membership =>
                    membership.UserId == accessRequest.UserId &&
                    membership.WorkspaceId == selectedWorkspaceId);

            if (!membershipExists)
            {
                _dbContext.WorkspaceMemberships.Add(new Data.Entities.WorkspaceMembership
                {
                    UserId = accessRequest.UserId,
                    WorkspaceId = selectedWorkspaceId,
                    Role = WorkspaceRole.Member
                });
            }

            accessRequest.Status = WorkspaceAccessRequestStatus.Approved;

            _dbContext.SaveChanges();

            TempData["WorkspaceMembershipManagementStatusMessage"] = membershipExists
                ? "Workspace access request approved. The user was already a workspace member."
                : "Workspace access request approved. The user was added as a workspace Member.";

            return RedirectToAction(nameof(AdminMembershipManagement));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectWorkspaceAccessRequest(int requestId)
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
                    WorkspaceAccessRequestManagementAccessDeniedMessage;

                return RedirectToAction(nameof(Index));
            }

            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace.Id;

            var accessRequest = _dbContext.WorkspaceAccessRequests
                .FirstOrDefault(request =>
                    request.Id == requestId &&
                    request.WorkspaceId == selectedWorkspaceId);

            if (accessRequest is null)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Workspace access request was not found.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            if (accessRequest.Status != WorkspaceAccessRequestStatus.Pending)
            {
                TempData["WorkspaceMembershipManagementStatusMessage"] =
                    "Workspace access request has already been processed.";

                return RedirectToAction(nameof(AdminMembershipManagement));
            }

            accessRequest.Status = WorkspaceAccessRequestStatus.Rejected;

            _dbContext.SaveChanges();

            TempData["WorkspaceMembershipManagementStatusMessage"] =
                "Workspace access request rejected. No workspace membership was created.";

            return RedirectToAction(nameof(AdminMembershipManagement));
        }
        

        private int? ResolveAuthenticatedUserId(AuthenticatedUserSession authenticatedUser)
        {
            if (authenticatedUser.UserId > 0)
            {
                return authenticatedUser.UserId;
            }

            if (string.IsNullOrWhiteSpace(authenticatedUser.Username))
            {
                return null;
            }

            return _authenticationService.GetUserByUsername(authenticatedUser.Username)?.Id;
        }

        private static string NormalizeChannelNameForComparison(string name)
        {
            return InputValidationRules.NormalizeTextForComparison(name);
        }

        private void SetChannelManagementAccessDeniedFeedbackForAuthenticatedUser()
        {
            if (_userSessionService.IsAuthenticated(HttpContext))
            {
                TempData["ChannelManagementAccessDeniedMessage"] = ChannelManagementAccessDeniedMessage;
            }
        }

        private bool CanManageChannelsInSelectedWorkspace()
        {
            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();

            return workspaceSelectionContext.SelectedWorkspace is not null &&
                   WorkspacePermissionRules.CanManageChannels(workspaceSelectionContext.SelectedWorkspaceRole);
        }

        private void SetSelectedWorkspaceRoleForLayout(WorkspaceRole? selectedWorkspaceRole)
        {
            ViewData["SelectedWorkspaceRole"] = selectedWorkspaceRole?.ToString();
        }

        private IActionResult? RedirectUnauthenticatedUserToLogin()
        {
            if (_userSessionService.IsAuthenticated(HttpContext))
            {
                return null;
            }

            return RedirectToAction(nameof(Login), new
            {
                returnUrl = GetCurrentLocalReturnUrl()
            });
        }

        private string GetCurrentLocalReturnUrl()
        {
            return string.Concat(Request.PathBase, Request.Path, Request.QueryString);
        }
    }
}



