using Microsoft.AspNetCore.Mvc;

namespace CollaborativeSWManagementSystem.Controllers
{
    public partial class HomeController
    {
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadFile(IFormFile uploadedFile, int channelId)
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
                    "A selected workspace is required before files can be uploaded.";

                return RedirectToAction(nameof(Index));
            }

            var result = await _fileAttachmentService.UploadAsync(
                uploadedFile,
                workspaceSelectionContext.SelectedWorkspace.Id,
                channelId,
                authenticatedUserId.Value);

            TempData["MessageManagementStatusMessage"] = result.Message;

            return RedirectToAction(nameof(Index), new { channelId = result.ChannelId ?? channelId });
        }

        [HttpGet]
        public IActionResult OpenAttachment(int attachmentId)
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
                    "A selected workspace is required before files can be opened.";

                return RedirectToAction(nameof(Index));
            }

            var result = _fileAttachmentService.GetOpenResult(
                attachmentId,
                workspaceSelectionContext.SelectedWorkspace.Id,
                authenticatedUserId.Value);

            if (!result.Success)
            {
                TempData["MessageManagementStatusMessage"] = result.Message;

                return RedirectToAction(nameof(Index), new { channelId = result.ChannelId });
            }

            var fileStream = new FileStream(result.PhysicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return File(fileStream, result.ContentType, result.DownloadFileName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAttachment(int attachmentId, int channelId)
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
                    "A selected workspace is required before files can be deleted.";

                return RedirectToAction(nameof(Index), new { channelId });
            }

            var result = _fileAttachmentService.DeleteAttachment(
                attachmentId,
                workspaceSelectionContext.SelectedWorkspace.Id,
                authenticatedUserId.Value);

            TempData["MessageManagementStatusMessage"] = result.Message;

            return RedirectToAction(nameof(Index), new { channelId = result.ChannelId ?? channelId });
        }
    }
}