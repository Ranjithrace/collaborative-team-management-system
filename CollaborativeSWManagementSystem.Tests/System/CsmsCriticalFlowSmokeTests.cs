using Microsoft.Playwright;
using Xunit;
using Xunit.Abstractions;

namespace CollaborativeSWManagementSystem.Tests.System;

[Collection(PlaywrightSmokeTestCollection.Name)]
[Trait("Jira", "CSMS-148")]
[Trait("Area", "PlaywrightSystemSmoke")]
public sealed class CsmsCriticalFlowSmokeTests : PlaywrightSmokeTestBase
{
    public CsmsCriticalFlowSmokeTests(ITestOutputHelper output)
        : base(output)
    {
    }

    [PlaywrightSmokeFact]
    [Trait("Category", "SystemSmoke")]
    [Trait("Jira", "CSMS-80")]
    [Trait("Jira", "CSMS-101")]
    [Trait("Jira", "CSMS-107")]
    [Trait("Jira", "CSMS-119")]
    [Trait("Jira", "CSMS-124")]
    [Trait("Area", "Authentication")]
    [Trait("Flow", "ValidLogin")]
    public async Task Valid_login_shows_seeded_default_workspace_and_general_channel()
    {
        await RunSmokeTestAsync("valid-login", async page =>
        {
            await LoginAsync(page, "admin", "Admin123!");

            await ExpectTextVisibleAsync(page, "admin");
            await ExpectTextVisibleAsync(page, "Channels");
            await ExpectTextVisibleAsync(page, "general");
            await ExpectTextVisibleAsync(page, "Write a message");
        });
    }

    [PlaywrightSmokeFact]
    [Trait("Category", "SystemSmoke")]
    [Trait("Jira", "CSMS-100")]
    [Trait("Jira", "CSMS-107")]
    [Trait("Area", "Authentication")]
    [Trait("Flow", "FailedLogin")]
    public async Task Failed_login_shows_understandable_error_feedback()
    {
        await RunSmokeTestAsync("failed-login", async page =>
        {
            await page.GotoAsync($"{BaseUrl}/Home/Login", new PageGotoOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle
            });

            await page.GetByLabel("Username").FillAsync("not-a-real-user");
            await page.GetByLabel("Password").FillAsync("WrongPassword123!");
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Log in" }).ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await ExpectTextVisibleAsync(page, "Invalid username or password.");
            await ExpectTextVisibleAsync(page, "Log in");
        });
    }

    [PlaywrightSmokeFact]
    [Trait("Category", "SystemSmoke")]
    [Trait("Jira", "CSMS-102")]
    [Trait("Jira", "CSMS-111")]
    [Trait("Jira", "CSMS-124")]
    [Trait("Jira", "CSMS-133")]
    [Trait("Area", "WorkspaceSwitching")]
    [Trait("Flow", "WorkspaceSwitchingAndScoping")]
    public async Task Workspace_switching_refreshes_visible_channels_and_messages_without_cross_workspace_leaks()
    {
        await RunSmokeTestAsync("workspace-switching-and-scoping", async page =>
        {
            var smokeWorkspaceName = UniqueSmokeName("pw-smoke-workspace");

            await LoginAsync(page, "admin", "Admin123!");
            await ExpectTextVisibleAsync(page, "Channels");
            await ExpectTextVisibleAsync(page, "general");
            await ExpectTextVisibleAsync(page, "Write a message");

            var originalWorkspaceName = await GetSelectedWorkspaceNameAsync(page);

            await ClickFirstVisibleAsync(
                page,
                page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "+ New workspace" }),
                page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "+ Create Workspace" }),
                page.GetByText("+ New workspace", new PageGetByTextOptions { Exact = true }),
                page.GetByText("+ Create Workspace", new PageGetByTextOptions { Exact = true }));

            await FillFirstVisibleAsync(
                page,
                smokeWorkspaceName,
                page.Locator("#createWorkspaceName"),
                page.Locator("input[name='workspaceName']"),
                page.GetByLabel("Workspace name"));

            await ClickFirstVisibleAsync(
                page,
                page.Locator("#createWorkspaceButton"),
                page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Create workspace" }),
                page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Create" }));

            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await ExpectWorkspaceSwitcherSelectedAsync(page, smokeWorkspaceName);
            await ExpectTextNotVisibleAsync(page, "Welcome to the CSMS workspace");

            await SelectWorkspaceByLabelAsync(page, originalWorkspaceName);
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await ExpectTextVisibleAsync(page, "general");
            await ExpectTextVisibleAsync(page, "Write a message");

            await SelectWorkspaceByLabelAsync(page, smokeWorkspaceName);
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await ExpectWorkspaceSwitcherSelectedAsync(page, smokeWorkspaceName);
            await ExpectTextNotVisibleAsync(page, "Welcome to the CSMS workspace");
        });
    }

    [PlaywrightSmokeFact]
    [Trait("Category", "SystemSmoke")]
    [Trait("Jira", "CSMS-120")]
    [Trait("Jira", "CSMS-131")]
    [Trait("Jira", "CSMS-135")]
    [Trait("Area", "SelectedWorkspaceRoles")]
    [Trait("Flow", "WorkspaceAdminRoleVisibility")]
    public async Task Workspace_admin_membership_role_shows_channel_and_workspace_management_actions()
    {
        await RunSmokeTestAsync("workspace-admin-role-ui", async page =>
        {
            await LoginAsync(page, "workspace-admin", "WorkspaceAdmin123!");

            await ExpectTextVisibleAsync(page, "workspace-admin");
            await ExpectTextVisibleAsync(page, "+ Add new channel");
            await ExpectTextVisibleAsync(page, "Rename channel");
            await ExpectTextVisibleAsync(page, "Delete channel");
            await ExpectTextVisibleAsync(page, "Workspace management");
        });
    }

    [PlaywrightSmokeFact]
    [Trait("Category", "SystemSmoke")]
    [Trait("Jira", "CSMS-120")]
    [Trait("Jira", "CSMS-131")]
    [Trait("Jira", "CSMS-135")]
    [Trait("Area", "SelectedWorkspaceRoles")]
    [Trait("Flow", "WorkspaceCoderRoleRestrictions")]
    public async Task Workspace_coder_membership_role_hides_admin_only_management_actions()
    {
        await RunSmokeTestAsync("workspace-coder-role-ui", async page =>
        {
            await LoginAsync(page, "workspace-coder", "Coder123!");

            await ExpectTextVisibleAsync(page, "workspace-coder");
            await ExpectTextVisibleAsync(page, "general");
            await ExpectTextNotVisibleAsync(page, "+ Add new channel");
            await ExpectTextNotVisibleAsync(page, "+ Create Channel");
            await ExpectTextNotVisibleAsync(page, "Rename channel");
            await ExpectTextNotVisibleAsync(page, "Delete channel");
            await ExpectTextNotVisibleAsync(page, "Workspace management");
            await ExpectTextNotVisibleAsync(page, "Membership management");
            await ExpectTextNotVisibleAsync(page, "+ Create User");
        });
    }

    [PlaywrightSmokeFact]
    [Trait("Category", "SystemSmoke")]
    [Trait("Jira", "CSMS-14")]
    [Trait("Jira", "CSMS-24")]
    [Trait("Jira", "CSMS-124")]
    [Trait("Area", "Messaging")]
    [Trait("Flow", "ValidMessageSend")]
    public async Task Valid_message_send_adds_new_message_to_selected_channel()
    {
        await RunSmokeTestAsync("valid-message-send", async page =>
        {
            var messageText = UniqueSmokeName("Playwright smoke message");

            await LoginAsync(page, "workspace-member", "WorkspaceMember123!");
            await ExpectTextVisibleAsync(page, "general");

            await page.Locator("#SendMessage_Message").FillAsync(messageText);
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Send" }).ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await ExpectTextVisibleAsync(page, messageText);
        });
    }

    [PlaywrightSmokeFact]
    [Trait("Category", "SystemSmoke")]
    [Trait("Jira", "CSMS-14")]
    [Trait("Jira", "CSMS-24")]
    [Trait("Area", "MessagingValidation")]
    [Trait("Flow", "EmptyMessageValidation")]
    public async Task Message_validation_blocks_empty_message_submission_with_visible_feedback()
    {
        await RunSmokeTestAsync("empty-message-validation", async page =>
        {
            await LoginAsync(page, "workspace-member", "WorkspaceMember123!");
            await ExpectTextVisibleAsync(page, "general");

            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Send" }).ClickAsync();

            await ExpectTextVisibleAsync(page, "Message cannot be empty.");
        });
    }

    [PlaywrightSmokeFact]
    [Trait("Category", "SystemSmoke")]
    [Trait("Jira", "CSMS-48")]
    [Trait("Jira", "CSMS-49")]
    [Trait("Jira", "CSMS-68")]
    [Trait("Jira", "CSMS-120")]
    [Trait("Jira", "CSMS-126")]
    [Trait("Jira", "CSMS-128")]
    [Trait("Area", "ChannelManagement")]
    [Trait("Flow", "ChannelCreateRenameDelete")]
    public async Task Channel_create_rename_and_delete_flow_works_for_workspace_admin_role()
    {
        await RunSmokeTestAsync("channel-create-rename-delete", async page =>
        {
            var channelName = UniqueSmokeName("pw-smoke-channel");
            var renamedChannelName = $"{channelName}-renamed";

            await LoginAsync(page, "workspace-admin", "WorkspaceAdmin123!");
            await ExpectTextVisibleAsync(page, "+ Add new channel");

            await ClickFirstVisibleAsync(
                page,
                page.GetByText("+ Add new channel", new PageGetByTextOptions { Exact = true }),
                page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "+ Add new channel" }));

            await page.Locator("#channelName").FillAsync(channelName);
            await page.Locator("#createChannelForm button[type='submit']").ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await ExpectLocatorContainsTextAsync(page, page.Locator("#selectedChannelTitle"), channelName);

            await page.Locator("button.rename-channel-button-inline").ClickAsync();
            await page.Locator("#renameChannelName").FillAsync(renamedChannelName);
            await page.Locator("#renameChannelForm button[type='submit']").ClickAsync();

            await ExpectLocatorContainsTextAsync(page, page.Locator("#selectedChannelTitle"), renamedChannelName);
            await ExpectTextVisibleAsync(page, renamedChannelName);

            await page.Locator("#deleteChannelActionButton").ClickAsync();
            await page.Locator("#confirmDeleteChannelButton").ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await ExpectTextVisibleAsync(page, "general");
            await ExpectTextNotVisibleAsync(page, renamedChannelName);
        });
    }

    private static async Task ClickFirstVisibleAsync(IPage page, params ILocator[] locators)
    {
        foreach (var locator in locators)
        {
            try
            {
                await locator.First.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 2_000
                });

                await locator.First.ClickAsync();
                return;
            }
            catch
            {
                // Try the next selector. CSMS-167 changed some UI labels, so the smoke test accepts known final variants.
            }
        }

        Assert.Fail("Could not find any expected visible control to click.");
    }

    private static async Task FillFirstVisibleAsync(IPage page, string value, params ILocator[] locators)
    {
        foreach (var locator in locators)
        {
            try
            {
                await locator.First.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 2_000
                });

                await locator.First.FillAsync(value);
                return;
            }
            catch
            {
                // Try the next selector.
            }
        }

        Assert.Fail("Could not find any expected visible input to fill.");
    }

    private static async Task SelectWorkspaceByLabelAsync(IPage page, string workspaceName)
    {
        var selectors = new[]
        {
            "#topbarWorkspaceSwitcher",
            "#workspaceSwitcher",
            "select[name='selectedWorkspaceId']",
            "select[name='workspaceId']"
        };

        foreach (var selector in selectors)
        {
            var locator = page.Locator(selector);

            try
            {
                if (await locator.CountAsync() == 0)
                {
                    continue;
                }

                await locator.First.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 2_000
                });

                var optionValue = await locator.First.EvaluateAsync<string?>(
                    @"(select, workspaceName) => {
                        const normalize = value => (value || '').trim().replace(/\s+/g, ' ');
                        const expected = normalize(workspaceName).toLowerCase();

                        for (const option of select.options) {
                            const text = normalize(option.textContent).toLowerCase();

                            if (text === expected || text.includes(expected)) {
                                return option.value;
                            }
                        }

                        return null;
                    }",
                    workspaceName);

                if (!string.IsNullOrWhiteSpace(optionValue))
                {
                    await locator.First.SelectOptionAsync(new[]
                    {
                        new SelectOptionValue { Value = optionValue }
                    });

                    return;
                }
            }
            catch
            {
                // Try the next possible workspace switcher.
            }
        }

        Assert.Fail($"Could not find a workspace switcher option with label '{workspaceName}'.");
    }

    private static async Task GetSelectedWorkspaceOptionAsync(
        IPage page,
        Func<string, Task> selectedWorkspaceNameAction)
    {
        var selectedWorkspaceName = await GetSelectedWorkspaceNameAsync(page);
        await selectedWorkspaceNameAction(selectedWorkspaceName);
    }

    private static async Task<string> GetSelectedWorkspaceNameAsync(IPage page)
    {
        var selectors = new[]
        {
            "#topbarWorkspaceSwitcher",
            "#workspaceSwitcher",
            "select[name='selectedWorkspaceId']",
            "select[name='workspaceId']"
        };

        foreach (var selector in selectors)
        {
            var locator = page.Locator(selector);

            try
            {
                if (await locator.CountAsync() == 0)
                {
                    continue;
                }

                await locator.First.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 2_000
                });

                var selectedText = await locator.First.EvaluateAsync<string>(
                    @"select => {
                        const option = select.options[select.selectedIndex];
                        return option ? option.textContent.trim().replace(/\s+/g, ' ') : '';
                    }");

                if (!string.IsNullOrWhiteSpace(selectedText))
                {
                    return selectedText;
                }
            }
            catch
            {
                // Try the next possible workspace switcher.
            }
        }

        Assert.Fail("Could not read the currently selected workspace name.");
        return string.Empty;
    }

    private static async Task ExpectWorkspaceSwitcherSelectedAsync(IPage page, string workspaceName)
    {
        var selectedWorkspaceName = await GetSelectedWorkspaceNameAsync(page);

        if (!selectedWorkspaceName.Contains(workspaceName, StringComparison.OrdinalIgnoreCase))
        {
            Assert.Fail(
                $"Expected selected workspace to contain '{workspaceName}', but selected workspace was '{selectedWorkspaceName}'.");
        }
    }
}