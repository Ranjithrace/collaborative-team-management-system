using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Controllers
{
    public partial class HomeController
    {
        private const int MessageSearchMaxResults = 50;
        private const int MessageSearchMaxQueryLength = 100;
        private const int MessageSearchSnippetContextLength = 70;
        private const int MessageSearchSnippetMaxLength = 180;

        [HttpGet]
        public IActionResult MessageSearch(string? q)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return unauthenticatedRedirect;
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();

            SetSelectedWorkspaceRoleForLayout(workspaceSelectionContext.SelectedWorkspaceRole);

            var viewModel = BuildMessageSearchViewModel(q, workspaceSelectionContext);

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult InlineMessageSearch(string? q)
        {
            var unauthenticatedRedirect = RedirectUnauthenticatedUserToLogin();
            if (unauthenticatedRedirect is not null)
            {
                return Unauthorized(new
                {
                    success = false,
                    validationMessage = "You must be logged in before searching messages."
                });
            }

            var workspaceSelectionContext = GetAuthenticatedWorkspaceSelectionContext();

            SetSelectedWorkspaceRoleForLayout(workspaceSelectionContext.SelectedWorkspaceRole);

            var viewModel = BuildMessageSearchViewModel(q, workspaceSelectionContext);

            return Json(new
            {
                success = string.IsNullOrWhiteSpace(viewModel.ValidationMessage),
                query = viewModel.Query,
                validationMessage = viewModel.ValidationMessage,
                hasSearched = viewModel.HasSearched,
                hasResults = viewModel.HasResults,
                maxResults = viewModel.MaxResults,
                selectedWorkspaceName = viewModel.SelectedWorkspaceName,
                results = viewModel.Results.Select(result =>
                {
                    var openUrl = Url.Action(nameof(Index), new { channelId = result.ChannelId }) ?? "/";

                    return new
                    {
                        messageId = result.MessageId,
                        channelId = result.ChannelId,
                        channelName = result.ChannelName,
                        author = result.Author,
                        createdAtDisplay = result.CreatedAtDisplay,
                        snippet = result.Snippet,
                        openUrl = $"{openUrl}#message-{result.MessageId}"
                    };
                })
            });
        }

        private MessageSearchViewModel BuildMessageSearchViewModel(
            string? submittedQuery,
            WorkspaceSelectionContext workspaceSelectionContext)
        {
            var query = submittedQuery?.Trim() ?? string.Empty;

            var viewModel = new MessageSearchViewModel
            {
                Query = query,
                SelectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace?.Id,
                SelectedWorkspaceName = workspaceSelectionContext.SelectedWorkspace?.Name ?? string.Empty,
                HasSelectedWorkspace = workspaceSelectionContext.SelectedWorkspace is not null,
                HasSearched = submittedQuery is not null,
                MaxResults = MessageSearchMaxResults
            };

            if (workspaceSelectionContext.SelectedWorkspace is null)
            {
                if (viewModel.HasSearched)
                {
                    viewModel.ValidationMessage =
                        "A selected workspace is required before messages can be searched.";
                }

                return viewModel;
            }

            if (!viewModel.HasSearched)
            {
                return viewModel;
            }

            if (string.IsNullOrWhiteSpace(query))
            {
                viewModel.ValidationMessage = "Enter search text before searching messages.";
                return viewModel;
            }

            if (query.Length > MessageSearchMaxQueryLength)
            {
                viewModel.ValidationMessage =
                    $"Search text must be {MessageSearchMaxQueryLength} characters or fewer.";

                return viewModel;
            }

            var selectedWorkspaceId = workspaceSelectionContext.SelectedWorkspace.Id;
            var normalizedQuery = query.ToLower();

            var matchingMessages = _dbContext.Messages
                .AsNoTracking()
                .Include(message => message.Channel)
                .Include(message => message.Author)
                .Where(message =>
                    message.WorkspaceId == selectedWorkspaceId &&
                    message.Channel.WorkspaceId == selectedWorkspaceId &&
                    !message.IsDeleted &&
                    message.Content.ToLower().Contains(normalizedQuery))
                .ToList();

            viewModel.Results = matchingMessages
                .OrderByDescending(message => message.CreatedAt)
                .Take(MessageSearchMaxResults)
                .Select(message => new MessageSearchResultViewModel
                {
                    MessageId = message.Id,
                    ChannelId = message.ChannelId,
                    ChannelName = message.Channel.Name,
                    Author = message.Author.Username,
                    CreatedAt = message.CreatedAt,
                    Snippet = BuildMessageSearchSnippet(message.Content, query)
                })
                .ToList();

            return viewModel;
        }

        private static string BuildMessageSearchSnippet(string content, string query)
        {
            var source = content ?? string.Empty;

            if (source.Length <= MessageSearchSnippetMaxLength)
            {
                return source;
            }

            var matchIndex = source.IndexOf(query, StringComparison.OrdinalIgnoreCase);

            if (matchIndex < 0)
            {
                return source[..MessageSearchSnippetMaxLength] + "...";
            }

            var start = Math.Max(0, matchIndex - MessageSearchSnippetContextLength);
            var end = Math.Min(
                source.Length,
                matchIndex + query.Length + MessageSearchSnippetContextLength);

            var snippet = source.Substring(start, end - start);

            if (start > 0)
            {
                snippet = "..." + snippet;
            }

            if (end < source.Length)
            {
                snippet += "...";
            }

            return snippet;
        }
    }
}
