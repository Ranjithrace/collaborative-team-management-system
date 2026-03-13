using System.Diagnostics;
using CollaborativeSWManagementSystem.Models;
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

        public IActionResult Index()
        {
            var workspace = _workspaceService.GetDefaultWorkspace();
            return View(workspace);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}