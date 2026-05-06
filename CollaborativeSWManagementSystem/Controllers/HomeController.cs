using CollaborativeSWManagementSystem.Data;
using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Models.Auth;
using CollaborativeSWManagementSystem.Models.ViewModels;
using CollaborativeSWManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace CollaborativeSWManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private const int InitialMessagePageSize = 10;
        private const int MaxMessageLength = MessageConstraints.MaxMessageLength;
        private const int MaxChannelNameLength = ChannelConstraints.MaxChannelNameLength;
        private const string PendingReturnUrlSessionKey = "PendingReturnUrl";
        private const string AdminRoleName = "Admin";
        private const string ChannelManagementAccessDeniedMessage =
            "You do not have permission to manage channels. Only Admin users can create or rename channels.";

        private readonly ILogger<HomeController> _logger;
        private readonly IWorkspaceService _workspaceService;
        private readonly IMessageService _messageService;
        private readonly IAuthenticationService _authenticationService;
        private readonly IUserSessionService _userSessionService;
        private readonly ApplicationDbContext _dbContext;

        public HomeController(
             ILogger<HomeController> logger,
             IWorkspaceService workspaceService,
             IMessageService messageService,
             IAuthenticationService authenticationService,
             IUserSessionService userSessionService,
             ApplicationDbContext dbContext)
        {
            _logger = logger;
            _workspaceService = workspaceService;
            _messageService = messageService;
            _authenticationService = authenticationService;
            _userSessionService = userSessionService;
            _dbContext = dbContext;
        }

        public IActionResult Index(int? channelId)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
            }

            var workspace = _workspaceService.GetDefaultWorkspace();

            var selectedChannel = workspace.Channels
                .FirstOrDefault(channel => channel.Id == channelId)
                ?? workspace.Channels.FirstOrDefault();

            var messageResult = selectedChannel is null
                ? new PagedMessagesResult()
                : _messageService.GetLatestMessages(selectedChannel.Id, InitialMessagePageSize);

            var viewModel = new HomeIndexViewModel
            {
                Workspace = workspace,
                SelectedChannel = selectedChannel,
                Messages = messageResult.Messages,
                LoadedMessageCount = messageResult.LoadedCount,
                HasOlderMessages = messageResult.HasOlderMessages,
                PageSize = InitialMessagePageSize
            };

            viewModel.SendMessage.ChannelId = selectedChannel?.Id ?? 0;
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
                Username = authenticatedUser.Username,
                Role = authenticatedUser.Role
            });

            var pendingReturnUrl = HttpContext.Session.GetString(PendingReturnUrlSessionKey);

            if (!string.IsNullOrWhiteSpace(pendingReturnUrl) && Url.IsLocalUrl(pendingReturnUrl))
            {
                HttpContext.Session.Remove(PendingReturnUrlSessionKey);
                return Redirect(pendingReturnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Logout()
        {
            _userSessionService.ClearAuthenticatedUser(HttpContext);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult LoadOlderMessages(int channelId, int loadedCount, int take = InitialMessagePageSize)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
            }

            var result = _messageService.GetOlderMessages(channelId, loadedCount, take);

            var payload = result.Messages.Select(message => new
            {
                id = message.Id,
                author = message.Author,
                rank = message.Rank.ToString(),
                content = message.Content,
                createdAtIso = message.CreatedAt.ToString("o"),
                createdAtDisplay = message.CreatedAt.ToLocalTime().ToString("dd MMM yyyy HH:mm")
            });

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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        [HttpPost]
        public IActionResult SendMessage(HomeIndexViewModel model)
        {
            var channelId = model.SendMessage.ChannelId;

            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);

            if (authenticatedUser is null || string.IsNullOrWhiteSpace(authenticatedUser.Username))
            {
                return RedirectToAction(nameof(Index), new { channelId });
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
                var workspace = _workspaceService.GetDefaultWorkspace();

                var selectedChannel = workspace.Channels
                    .FirstOrDefault(c => c.Id == channelId);

                var pageSize = model.PageSize > 0 ? model.PageSize : InitialMessagePageSize;
                var loadedCount = model.LoadedMessageCount > 0
                    ? model.LoadedMessageCount
                    : pageSize;

                var messageResult = selectedChannel is null
                    ? new PagedMessagesResult()
                    : _messageService.GetLatestMessages(channelId, loadedCount);

                model.Workspace = workspace;
                model.SelectedChannel = selectedChannel;
                model.Messages = messageResult.Messages;
                model.LoadedMessageCount = messageResult.LoadedCount;
                model.HasOlderMessages = messageResult.HasOlderMessages;
                model.PageSize = pageSize;

                model.SendMessage.ChannelId = channelId;
                model.SendMessage.Message = message;

                return View("Index", model);
            }

            var messageWasSaved = _messageService.AddMessage(
                channelId,
                message,
                authenticatedUser.Username);

            if (!messageWasSaved)
            {
                var workspace = _workspaceService.GetDefaultWorkspace();

                var selectedChannel = workspace.Channels
                    .FirstOrDefault(c => c.Id == channelId);

                var pageSize = model.PageSize > 0 ? model.PageSize : InitialMessagePageSize;
                var loadedCount = model.LoadedMessageCount > 0
                    ? model.LoadedMessageCount
                    : pageSize;

                var messageResult = selectedChannel is null
                    ? new PagedMessagesResult()
                    : _messageService.GetLatestMessages(channelId, loadedCount);

                model.Workspace = workspace;
                model.SelectedChannel = selectedChannel;
                model.Messages = messageResult.Messages;
                model.LoadedMessageCount = messageResult.LoadedCount;
                model.HasOlderMessages = messageResult.HasOlderMessages;
                model.PageSize = pageSize;

                model.SendMessage.ChannelId = channelId;
                model.SendMessage.Message = message;

                ModelState.AddModelError(
                    $"{nameof(model.SendMessage)}.{nameof(model.SendMessage.Message)}",
                    "Message could not be saved.");

                return View("Index", model);
            }

            return RedirectToAction("Index", new { channelId });
        }

        [HttpPost]
        public IActionResult CreateChannel(string channelName, int? currentChannelId)
        {
            if (!HasAuthenticatedAdminUser())
            {
                SetChannelManagementAccessDeniedFeedbackForAuthenticatedUser();

                return RedirectToAction(nameof(Index), new { channelId = currentChannelId });
            }

            if (string.IsNullOrWhiteSpace(channelName))
            {
                var workspace = _workspaceService.GetDefaultWorkspace();

                var selectedChannel = workspace.Channels
                    .FirstOrDefault(channel => channel.Id == currentChannelId)
                    ?? workspace.Channels.FirstOrDefault();

                var messageResult = selectedChannel is null
                    ? new PagedMessagesResult()
                    : _messageService.GetLatestMessages(selectedChannel.Id, InitialMessagePageSize);

                var viewModel = new HomeIndexViewModel
                {
                    Workspace = workspace,
                    SelectedChannel = selectedChannel,
                    Messages = messageResult.Messages,
                    LoadedMessageCount = messageResult.LoadedCount,
                    HasOlderMessages = messageResult.HasOlderMessages,
                    PageSize = InitialMessagePageSize
                };

                viewModel.SendMessage.ChannelId = selectedChannel?.Id ?? 0;

                ViewData["CreateChannelValidationMessage"] = "Channel name is required.";
                ViewData["ShowCreateChannelForm"] = true;
                ViewData["CreateChannelName"] = channelName ?? string.Empty;

                return View("Index", viewModel);
            }

            var trimmedChannelName = channelName.Trim();

            if (trimmedChannelName.Length > MaxChannelNameLength)
            {
                var workspaceForMaxLengthValidation = _workspaceService.GetDefaultWorkspace();

                var selectedChannel = workspaceForMaxLengthValidation.Channels
                    .FirstOrDefault(channel => channel.Id == currentChannelId)
                    ?? workspaceForMaxLengthValidation.Channels.FirstOrDefault();

                var messageResult = selectedChannel is null
                    ? new PagedMessagesResult()
                    : _messageService.GetLatestMessages(selectedChannel.Id, InitialMessagePageSize);

                var viewModel = new HomeIndexViewModel
                {
                    Workspace = workspaceForMaxLengthValidation,
                    SelectedChannel = selectedChannel,
                    Messages = messageResult.Messages,
                    LoadedMessageCount = messageResult.LoadedCount,
                    HasOlderMessages = messageResult.HasOlderMessages,
                    PageSize = InitialMessagePageSize
                };

                viewModel.SendMessage.ChannelId = selectedChannel?.Id ?? 0;

                ViewData["CreateChannelValidationMessage"] =
                    $"Channel name cannot exceed {MaxChannelNameLength} characters.";
                ViewData["ShowCreateChannelForm"] = true;
                ViewData["CreateChannelName"] = channelName ?? string.Empty;

                return View("Index", viewModel);
            }

            var normalizedSubmittedName = NormalizeChannelNameForComparison(trimmedChannelName);

            var workspaceForDuplicateCheck = _workspaceService.GetDefaultWorkspace();

            var duplicateChannelExists = workspaceForDuplicateCheck.Channels.Any(existingChannel =>
                NormalizeChannelNameForComparison(existingChannel.Name) == normalizedSubmittedName);

            if (duplicateChannelExists)
            {
                var selectedChannel = workspaceForDuplicateCheck.Channels
                    .FirstOrDefault(channel => channel.Id == currentChannelId)
                    ?? workspaceForDuplicateCheck.Channels.FirstOrDefault();

                var messageResult = selectedChannel is null
                    ? new PagedMessagesResult()
                    : _messageService.GetLatestMessages(selectedChannel.Id, InitialMessagePageSize);

                var viewModel = new HomeIndexViewModel
                {
                    Workspace = workspaceForDuplicateCheck,
                    SelectedChannel = selectedChannel,
                    Messages = messageResult.Messages,
                    LoadedMessageCount = messageResult.LoadedCount,
                    HasOlderMessages = messageResult.HasOlderMessages,
                    PageSize = InitialMessagePageSize
                };

                viewModel.SendMessage.ChannelId = selectedChannel?.Id ?? 0;

                ViewData["CreateChannelValidationMessage"] = "Channel name already exists.";
                ViewData["ShowCreateChannelForm"] = true;
                ViewData["CreateChannelName"] = channelName ?? string.Empty;

                return View("Index", viewModel);
            }

            var newChannel = _workspaceService.AddChannel(trimmedChannelName);

            return RedirectToAction("Index", new { channelId = newChannel.Id });
        }

        [HttpPost]
        public IActionResult RenameChannel(int channelId, string channelName)
        {
            if (!HasAuthenticatedAdminUser())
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

            var workspace = _workspaceService.GetDefaultWorkspace();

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
                var messageResult = _messageService.GetLatestMessages(selectedChannel.Id, InitialMessagePageSize);

                var viewModel = new HomeIndexViewModel
                {
                    Workspace = workspace,
                    SelectedChannel = selectedChannel,
                    Messages = messageResult.Messages,
                    LoadedMessageCount = messageResult.LoadedCount,
                    HasOlderMessages = messageResult.HasOlderMessages,
                    PageSize = InitialMessagePageSize
                };

                viewModel.SendMessage.ChannelId = selectedChannel.Id;

                ViewData["ShowRenameChannelForm"] = true;
                ViewData["RenameChannelName"] = channelName ?? string.Empty;
                ViewData["RenameChannelValidationMessage"] = validationMessage;

                return View("Index", viewModel);
            }

            Channel renamedChannel;

            try
            {
                renamedChannel = _workspaceService.RenameChannel(channelId, trimmedChannelName);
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

        private static string NormalizeChannelNameForComparison(string name)
        {
            return Regex.Replace(name.Trim(), @"\s+", " ").ToLowerInvariant();
        }

        private void SetChannelManagementAccessDeniedFeedbackForAuthenticatedUser()
        {
            if (_userSessionService.IsAuthenticated(HttpContext))
            {
                TempData["ChannelManagementAccessDeniedMessage"] = ChannelManagementAccessDeniedMessage;
            }
        }

        private bool HasAuthenticatedAdminUser()
        {
            var authenticatedUser = _userSessionService.GetAuthenticatedUser(HttpContext);

            if (authenticatedUser is null || string.IsNullOrWhiteSpace(authenticatedUser.Username))
            {
                return false;
            }

            if (string.Equals(authenticatedUser.Role, AdminRoleName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var normalizedUsername = authenticatedUser.Username.Trim();

            var persistedUser = _dbContext.Users
                .AsNoTracking()
                .FirstOrDefault(user => EF.Functions.Collate(user.Username, "NOCASE") == normalizedUsername);

            return persistedUser is not null
                && string.Equals(persistedUser.Role, AdminRoleName, StringComparison.OrdinalIgnoreCase);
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