# Collaborative SW Management System

KTU Software Engineering project.

## Project Overview
Collaborative SW Management System is a team collaboration app project.
The project is being developed incrementally across multiple sprints. The current direction is to build a workspace-based collaboration system where a **Workspace represents a company/team space**. Users can belong to workspaces through memberships, and workspace roles are used as the foundation for workspace-specific permissions.

Sprint 1 delivered the first usable MVP slice focused on basic text-based communication inside the app.
Sprint 2 extended that MVP with channel creation, channel-name validation, and messaging quality improvements.
Sprint 3 extended the MVP further with channel rename functionality and messaging stability/polish improvements.
Sprint 4 added authentication/session behavior, database-backed persistence, and basic role-based channel management.
Sprint 5 focuses on workspace foundation, workspace switching, workspace membership/account management, workspace-based permission cleanup, password hashing/security cleanup, and channel delete MVP work.

## Current Project Status
- Sprint 1 is completed.
- Sprint 2 is completed.
- Sprint 3 is completed.
- Sprint 4 is completed.
- Sprint 5 is in progress.

Sprint 5 focuses on:
- workspace foundation and switching
- workspace account and membership management
- workspace-based permission cleanup
- password hashing and login security cleanup
- channel delete MVP
- Sprint 5 documentation, manual testing, and regression testing

## Sprint 1 Completed Scope
Sprint 1 included:
- default workspace
- default text channels
- channel list in sidebar
- opening/switching channels
- displaying messages for the selected channel
- message input field and send button
- sending a basic message
- preventing empty message sending
- showing message author and timestamp
- showing an empty state when a selected channel has no messages
- highlighting the active selected channel

## Sprint 2 Completed Scope
Sprint 2 included:
- creating additional text channels in the default workspace
- create-channel UI and create-channel flow
- refreshing the sidebar with newly created channels
- auto-selecting the newly created channel after creation
- channel name validation:
  - preventing empty channel names
  - preventing duplicate channel names
  - enforcing maximum channel name length
  - keeping entered channel name after validation failure
- maximum message length validation
- remaining character count in the message composer
- validation message when message exceeds maximum length
- Sprint 2 documentation, manual testing, and regression testing

## Sprint 3 Completed Scope
Sprint 3 included:
- channel rename UI and rename flow
- rename validation and validation-state support
- refreshing the selected-channel header and sidebar label after successful rename
- fixing the carried-over invalid-submit paging state issue from Sprint 2
- improving long unbroken message content wrapping in the message list
- Sprint 3 documentation, manual testing, and regression testing

## Sprint 4 Completed Scope
Sprint 4 included:
- login and logout flow
- authenticated user session support
- login failure feedback and return-after-login behavior
- redirecting unauthenticated users away from the main collaboration view
- database models, migration, and seeded core data for users, channels, and messages
- loading channels and messages from the database
- persisting messages, channel creation, and channel rename to the database
- basic role-based channel management using authenticated user and admin/member behavior
- hiding admin-only channel-management actions from non-admin users in the UI
- access-denied feedback for blocked channel-management actions
- Sprint 4 documentation, manual testing, and regression testing

## Sprint 5 Current Focus
Sprint 5 is focused on moving the app from a single default-workspace collaboration MVP toward a workspace-based collaboration foundation.

For the current project direction, a **Workspace represents the company/team space**. There is no separate Company model in Sprint 5.

Sprint 5 includes:

### Workspace Foundation and Switching
- workspace and workspace membership database support
- default workspace and workspace membership seed data
- loading available workspaces for the authenticated user
- loading the selected-workspace role for the authenticated user
- rendering a workspace switcher
- switching the selected workspace and refreshing workspace-specific app content
- creating a new workspace and assigning the creator as workspace owner
- workspace-name validation and feedback

### Workspace Account and Membership Management
- workspace access request screen
- submitting workspace access requests with validation and pending status
- admin membership management view
- approving or rejecting workspace access requests
- adding existing users to a workspace
- removing users from a workspace
- updating workspace roles
- admin-created user account flow with initial password and workspace role assignment

### Workspace Permissions and Security Cleanup
- hashed stored passwords and hashed-password verification in login flow
- moving channel create, rename, and delete permissions toward selected-workspace roles
- hiding channel-management actions based on selected-workspace role
- access-denied feedback for blocked workspace and channel-management actions

### Channel Delete MVP
- rendering delete-channel action and confirmation for authorized workspace admins or owners
- submitting delete-channel flow with safe fallback selected channel
- keeping delete behavior scoped to the selected workspace/channel context

### Sprint 5 Quality and Documentation
- README update for Sprint 5 project status
- Sprint 5 Confluence feature pages
- linking Sprint 5 Jira tickets from feature documentation pages
- Sprint 5 manual and regression test checklist
- Sprint 5 checklist execution and result recording

## Later Scope / Not Current Focus
Planned for later sprints or later project expansion, not the current Sprint 5 focus:
- file management / file upload
- search
- task board / Trello-style features
- voice channels
- chatbot support, if still kept in final scope
- public registration
- invitation links
- password reset
- forced password change after first login
- more advanced permissions/access-control rules beyond the current Sprint 5 workspace-role cleanup

## Tech / Environment
- Language: C#
- Framework: ASP.NET Core MVC
- Database: SQLite with EF Core for local development
- IDE: Visual Studio
- Repository: GitHub

## Branch Naming Rule
Use one branch per ticket in the following format:

`surname/type/ticket-id/short-description`

Where:
- `surname` = your surname
- `type` = `task` or `story`
- `ticket-id` = Jira ticket key (for example `CSMS-116`)
- `short-description` = short hyphenated description/title of the work

### Examples
- `rackauskas/task/CSMS-116/update-readme-sprint-5-status`
- `ryzhenkov/story/CSMS-102/render-workspace-switcher`
- `loda/task/CSMS-119/create-workspace-membership-migration`
- `rajagopalan/story/CSMS-107/hash-stored-passwords`
- `mshvidobadze/story/CSMS-111/switch-selected-workspace`

## Basic Run Instructions
1. Clone the repository.
2. Open the solution in Visual Studio.
3. Open the terminal in the `CollaborativeSWManagementSystem` project directory.
4. Restore packages, apply database migrations, and build the project.
5. Run the application.
6. If the browser does not open automatically, open `http://localhost:5292/`.

Recommended commands from the `CollaborativeSWManagementSystem` project directory:

```bash
dotnet restore
dotnet ef database update
dotnet build
dotnet run
```

If `dotnet ef` is not available locally, install it first:

```bash
dotnet tool install --global dotnet-ef
```

## Database Setup

The project uses EF Core with SQLite for local development.

From the `CollaborativeSWManagementSystem` project directory, apply the current schema and seed data with:

```bash
dotnet ef database update
```

To verify available migrations:

```bash
dotnet ef migrations list
```

Expected migrations include:

```text
20260429120000_InitialSprint4Persistence
20260506130000_CreateWorkspaceMemberships
```

### Resetting the Local Development Database

If seed data or local test credentials do not match the current branch, reset the local development database and reapply migrations:

```bash
dotnet ef database drop --force
dotnet ef database update
```

This deletes local test data. Use it only for the local development database.

A reset may be useful after Sprint 5 seed-data changes such as **CSMS-119 — Create migration and seed default workspace memberships**.

## Seeded Local/Demo Test Users

After the Sprint 5 workspace membership seed data is applied, the local/demo users are:

| Username | Password | Global Role | Default Workspace Role |
|---|---|---|---|
| `admin` | `Admin123!` | Admin | Owner |
| `member` | `Member123!` | Member | Member |
| `workspace-owner` | `Owner123!` | Member | Owner |
| `workspace-admin` | `WorkspaceAdmin123!` | Member | Admin |
| `workspace-coder` | `Coder123!` | Member | Coder |
| `workspace-member` | `WorkspaceMember123!` | Member | Member |

The global role is kept for existing authentication/session compatibility. Sprint 5 workspace behavior should use workspace membership roles where applicable.

## Team Workflow
- Each person is responsible for creating and/or updating their own Jira tickets.
- Every coding ticket should be implemented on its own fresh Git branch.
- When the work is ready, it should be pushed to GitHub and submitted through a pull request.
- Pull requests to `main` require review before merging.
- Review conversations must be resolved before merging.
- If new commits are pushed to a pull request, stale approvals are dismissed and the pull request must be reviewed again.
- Before a coding ticket is marked done, the related code must be reviewed by at least two teammates and merged into `main`.
- Jira tickets should be updated when work starts and when it is finished.
- Ticket descriptions and acceptance criteria should be written clearly and in enough detail so expectations are understandable for teammates.
- Ticket scope should be checked against the full current sprint ticket list to reduce overlap with neighboring tickets.
- Merged task/story branches may be deleted after merge.
- Backup branches are created only when needed for safety or larger milestones.

## Code Ownership
A `CODEOWNERS` file is configured for the repository so code owner review can be enforced for pull requests when needed.


## Running Playwright Smoke Tests

The CSMS Playwright smoke tests are browser/system tests. They open the real MVC application in a browser, so the app must be running locally before the tests start.

These tests are opt-in. A normal `dotnet test` run may skip them unless `CSMS_RUN_PLAYWRIGHT_SMOKE=true` is set. Skipped Playwright tests should not be counted as executed smoke-test evidence.

Use two terminals:

- Terminal 1 keeps the MVC app running.
- Terminal 2 installs Playwright Chromium if needed and runs the smoke tests against the running app.

Open both terminals in the `CollaborativeSWManagementSystem` main project folder:

```text
path\to\Collaborative-SW-Management-System\CollaborativeSWManagementSystem
```

### Terminal 1 — run the MVC app

```powershell
dotnet restore
dotnet ef database update
dotnet build
dotnet run
```

Keep this terminal open until the app shows:

```text
Now listening on: http://localhost:5292
Application started.
```

### Terminal 2 — run the Playwright smoke tests

```powershell
dotnet build ..\CollaborativeSWManagementSystem.Tests\CollaborativeSWManagementSystem.Tests.csproj

powershell -ExecutionPolicy Bypass -File ..\CollaborativeSWManagementSystem.Tests\bin\Debug\net8.0\playwright.ps1 install chromium

$env:CSMS_RUN_PLAYWRIGHT_SMOKE="true"
$env:CSMS_BASE_URL="http://localhost:5292"

dotnet test ..\CollaborativeSWManagementSystem.Tests\CollaborativeSWManagementSystem.Tests.csproj --filter "Category=SystemSmoke" --logger "trx;LogFileName=CSMS-148-playwright-smoke.trx" --results-directory ..\CollaborativeSWManagementSystem.Tests\TestResults

Remove-Item Env:\CSMS_RUN_PLAYWRIGHT_SMOKE
Remove-Item Env:\CSMS_BASE_URL
```

Expected result:

```text
Test summary: total: 8; failed: 0; succeeded: 8; skipped: 0
```

After the tests finish, stop the app in Terminal 1 with `Ctrl + C`.

Generated smoke-test evidence is written under:

```text
CollaborativeSWManagementSystem.Tests/TestResults/
```
