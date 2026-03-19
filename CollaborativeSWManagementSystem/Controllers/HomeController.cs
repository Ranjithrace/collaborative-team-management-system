using System.Diagnostics;
using System.Linq;
using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Models.ViewModels;
using CollaborativeSWManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace CollaborativeSWManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private const int InitialMessagePageSize = 10;

        private readonly ILogger<HomeController> _logger;
        private readonly IWorkspaceService _workspaceService;
        private readonly IMessageService _messageService;

        public HomeController(
            ILogger<HomeController> logger,
            IWorkspaceService workspaceService,
            IMessageService messageService)
        {
            _logger = logger;
            _workspaceService = workspaceService;
            _messageService = messageService;
        }

        public IActionResult Index(int? channelId)
        {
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

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult LoadOlderMessages(int channelId, int loadedCount, int take = InitialMessagePageSize)
        {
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
        public IActionResult SendMessage(int channelId, string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                _messageService.AddMessage(channelId, message);
            }

            return RedirectToAction("Index", new { channelId = channelId });
        }
    }
}