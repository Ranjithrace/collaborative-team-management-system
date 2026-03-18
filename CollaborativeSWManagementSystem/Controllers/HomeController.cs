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
        private readonly ILogger<HomeController> _logger;
        private readonly IWorkspaceService _workspaceService;

        public HomeController(ILogger<HomeController> logger, IWorkspaceService workspaceService)
        {
            _logger = logger;
            _workspaceService = workspaceService;
        }

        public IActionResult Index(int? channelId)
        {
            var workspace = _workspaceService.GetDefaultWorkspace();

            var selectedChannel = workspace.Channels
                .FirstOrDefault(channel => channel.Id == channelId)
                ?? workspace.Channels.FirstOrDefault();

            var viewModel = new HomeIndexViewModel
            {
                Workspace = workspace,
                SelectedChannel = selectedChannel
            };

            return View(viewModel);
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
    }
}