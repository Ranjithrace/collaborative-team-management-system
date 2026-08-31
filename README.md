# Collaborative SW Management System

KTU Software Engineering project.

## Project Overview

Collaborative SW Management System is a workspace-based team collaboration application.

The system is built around the Workspace concept. A Workspace represents a company/team space where users collaborate through workspace-scoped channels, messages, membership roles, access requests, and related management flows. There is no separate Company model in the current implementation.

The project was developed incrementally across six sprints. Earlier sprints delivered the messaging/channel MVP, authentication, database-backed persistence, and workspace foundation. The final Sprint 6 work focused on account/onboarding improvements, workspace lifecycle and access-request cleanup, message/file management, automated testing evidence, GitHub Actions verification, diagrams, final documentation, and demo readiness.

## Current Project Status

Sprint 1 is completed.
Sprint 2 is completed.
Sprint 3 is completed.
Sprint 4 is completed.
Sprint 5 is completed.
Sprint 6 is the final sprint and contains the final implemented/documented project scope.

At a high level, the current system supports:

* authenticated login/logout with hashed password verification;
* workspace-based collaboration;
* workspace memberships and selected-workspace roles;
* workspace-scoped channels and messages;
* channel create, rename, and delete flows;
* workspace creation, switching, rename, and delete flows;
* workspace access requests and membership management;
* admin-created users with workspace role assignment;
* password-management improvements;
* public registration and safe no-workspace onboarding;
* message edit/delete with ownership and moderation rules;
* channel file upload/download/delete with message-linked attachments;
* automated unit, integration, and browser/system smoke tests;
* GitHub Actions restore/build/test verification;
* local SQLite persistence for development/demo use.

Features that are not completed in the final merged build should be listed under Future Scope / Known Limitations instead of being described as implemented.

## Sprint 1 Completed Scope

Sprint 1 included:

* default workspace;
* default text channels;
* channel list in sidebar;
* opening/switching channels;
* displaying messages for the selected channel;
* message input field and send button;
* sending a basic message;
* preventing empty message sending;
* showing message author and timestamp;
* showing an empty state when a selected channel has no messages;
* highlighting the active selected channel.

## Sprint 2 Completed Scope

Sprint 2 included:

* creating additional text channels in the default workspace;
* create-channel UI and create-channel flow;
* refreshing the sidebar with newly created channels;
* auto-selecting the newly created channel after creation;
* channel name validation:

  * preventing empty channel names;
  * preventing duplicate channel names;
  * enforcing maximum channel name length;
  * keeping entered channel name after validation failure;
* maximum message length validation;
* remaining character count in the message composer;
* validation message when message exceeds maximum length;
* Sprint 2 documentation, manual testing, and regression testing.

## Sprint 3 Completed Scope

Sprint 3 included:

* channel rename UI and rename flow;
* rename validation and validation-state support;
* refreshing the selected-channel header and sidebar label after successful rename;
* fixing the carried-over invalid-submit paging state issue from Sprint 2;
* improving long unbroken message content wrapping in the message list;
* Sprint 3 documentation, manual testing, and regression testing.

## Sprint 4 Completed Scope

Sprint 4 included:

* login and logout flow;
* authenticated user session support;
* login failure feedback and return-after-login behavior;
* redirecting unauthenticated users away from the main collaboration view;
* database models, migration, and seeded core data for users, channels, and messages;
* loading channels and messages from the database;
* persisting messages, channel creation, and channel rename to the database;
* initial role-based channel management, later replaced/refined by selected-workspace role permissions;
* hiding admin-only channel-management actions from non-admin users in the UI;
* access-denied feedback for blocked channel-management actions;
* Sprint 4 documentation, manual testing, and regression testing.

## Sprint 5 Completed Scope

Sprint 5 moved the app from a single default-workspace collaboration MVP toward a workspace-based collaboration foundation.

For the current project direction, a Workspace represents the company/team space. There is no separate Company model.

Sprint 5 included:

### Workspace Foundation and Switching

* workspace and workspace membership database support;
* default workspace and workspace membership seed data;
* loading available workspaces for the authenticated user;
* loading the selected-workspace role for the authenticated user;
* rendering a workspace switcher;
* switching the selected workspace and refreshing workspace-specific app content;
* creating a new workspace and assigning the creator as workspace owner;
* workspace-name validation and feedback.

### Workspace Account and Membership Management

* workspace access request screen;
* submitting workspace access requests with validation and pending status;
* admin membership management view;
* approving or rejecting workspace access requests;
* adding existing users to a workspace;
* removing users from a workspace;
* updating workspace roles;
* admin-created user account flow with initial password and workspace role assignment.

### Workspace Permissions and Security Cleanup

* hashed stored passwords and hashed-password verification in login flow;
* channel create, rename, and delete permissions moved toward selected-workspace roles;
* hiding channel-management actions based on selected-workspace role;
* access-denied feedback for blocked workspace and channel-management actions;
* selected-workspace role display and message badge consistency improvements.

### Channel Delete MVP

* rendering delete-channel action and confirmation for authorized workspace Admins or Owners;
* submitting delete-channel flow with safe fallback selected channel;
* keeping delete behavior scoped to the selected workspace/channel context.

### Sprint 5 Quality and Documentation

* README update for Sprint 5 project status;
* Sprint 5 Confluence feature pages;
* Sprint 5 manual and regression test checklist;
* Sprint 5 checklist execution and result recording.

## Sprint 6 Final Scope

Sprint 6 is the final sprint. It focuses on final product improvements, quality/testing evidence, diagrams, final documentation, and demo readiness.

### Account and Onboarding

Sprint 6 includes:

* shared password requirements;
* authenticated change-password flow;
* current-password verification before password change;
* forced password change for temporary/admin-created/reset passwords;
* Owner/Admin reset-password flow with selected-workspace role hierarchy;
* forgot-password request page with safe feedback and no false email-sending claim;
* public registration from the login page;
* hashed password storage for registered users;
* safe no-workspace onboarding state for newly registered users.

### Workspace Lifecycle and Access Requests

Sprint 6 includes:

* workspace rename and delete behavior;
* workspace lifecycle validation and feedback;
* safe no-workspace handling after workspace deletion;
* improved workspace access request entry point;
* pending request status visibility;
* removed-member request cleanup so old approved/rejected history does not permanently block re-requesting access;
* server-side access request checks for active membership and pending request state.

### Messaging and File Management

Sprint 6 includes:

* message edit/delete support;
* persisted message author identity used for ownership checks;
* Owner/Admin message delete moderation;
* selected-workspace/channel scoping for message edit/delete;
* file upload as message-linked attachments;
* safe local file storage outside public/static folders;
* server-generated stored file names;
* attachment metadata persistence;
* open/download through server-side attachment lookup;
* attachment delete with safe cleanup behavior;
* default 10 MB upload limit;
* fixed-size image thumbnail preview and simple image overlay where feasible.

### Security, Persistence, and Permission Cleanup

Sprint 6 includes:

* local SQLite database configured outside public/static folders;
* local database files ignored by Git;
* password hashes verified as stored hashes, not plaintext;
* legacy global User.Role deprecated for workspace permissions;
* selected-workspace WorkspaceMembership.Role kept as the source of truth for workspace-specific permissions.

### Testing, CI, and Evidence

Sprint 6 includes:

* automated unit tests;
* database-backed integration tests;
* Playwright browser/system smoke tests;
* GitHub Actions restore/build/test workflow;
* generated TRX test reports;
* Playwright screenshots/traces where smoke tests are executed;
* testing evidence and traceability documentation;
* final manual/demo regression checklist and clean-database verification.

### Diagrams and Final Documentation

Sprint 6 includes:

* required UML/MagicDraw diagrams prepared for final documentation;
* Sprint 6 Confluence feature/evidence pages;
* final README update;
* final project overview documentation;
* final demo readiness and known limitations notes.

## Future Scope / Known Limitations

The following areas are not part of the final implemented build unless they are completed and merged before final submission:

* invitation links and email invitations;
* real email-based password recovery;
* external authentication providers;
* full user profile system;
* cloud file storage integration;
* antivirus scanning for uploaded files;
* advanced file previews, galleries, media players, or image editing;
* task board / Trello-style project management features;
* voice channels;
* notification, mention, unread, or read-receipt system;
* full audit/history system for message edits/deletes;
* advanced custom permission matrix beyond selected workspace roles;
* production database deployment hardening beyond documented local/demo SQLite guidance.

If workspace-wide search or custom workspace display roles are not completed in the final merged build, keep them in future scope:

* workspace-wide or channel-level message search;
* custom workspace display roles and role colors.

## Tech / Environment

Language: C#
Framework: ASP.NET Core MVC
Database: SQLite with EF Core for local development/demo persistence
Testing: xUnit, EF Core integration tests, Playwright browser/system smoke tests
CI: GitHub Actions restore/build/test verification
IDE: Visual Studio
Repository: GitHub

## Basic Run Instructions

Clone the repository.

Open the solution in Visual Studio.

Open a terminal in the repository root or the main project folder.

Restore packages.

Apply EF Core migrations.

Build the solution.

Run the MVC application.

If the browser does not open automatically, open:

`http://localhost:5292/`

### Recommended commands from the repository root:

```bash
dotnet restore .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.sln
dotnet ef database update --project .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.csproj
dotnet build .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.sln
dotnet run --project .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.csproj
```

If you are already inside the `CollaborativeSWManagementSystem` project folder, use:

```bash
dotnet restore .\CollaborativeSWManagementSystem.sln
dotnet ef database update --project .\CollaborativeSWManagementSystem.csproj
dotnet build .\CollaborativeSWManagementSystem.sln
dotnet run
```

If `dotnet ef` is not available locally, install it first:

```bash
dotnet tool install --global dotnet-ef
```

## Database Setup

The project uses EF Core with SQLite for local development/demo persistence.

Apply the current schema and seed data with:

```bash
dotnet ef database update --project .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.csproj
```

If you are already inside the `CollaborativeSWManagementSystem` project folder, use:

```bash
dotnet ef database update --project .\CollaborativeSWManagementSystem.csproj
```

To verify available migrations:

```bash
dotnet ef migrations list --project .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.csproj
```

If you are already inside the `CollaborativeSWManagementSystem` project folder, use:

```bash
dotnet ef migrations list --project .\CollaborativeSWManagementSystem.csproj
```

Expected migrations include:

```text
20260429120000_InitialSprint4Persistence
20260506130000_CreateWorkspaceMemberships
20260507181008_ScopeChannelsAndMessagesToWorkspace
20260513083826_AddWorkspaceAccessRequests
20260515085837_SeedRequestableWorkspaceForAccessRequests
20260523102050_AddMessageEditDeleteMetadata
20260525164031_AddPasswordManagementState
20260526004027_AddFileAttachments
```

The exact migration list may grow if final Sprint 6 changes add more migrations. Use `dotnet ef migrations list` to verify the current local branch.

## Local SQLite Database Location

Local SQLite database files are development/demo artifacts. They should not be committed to the repository and should not be placed under public/static folders such as `wwwroot`.

The project uses a local ignored database folder for development/demo database files:

```text
.local/
```

Common SQLite local database file patterns should remain ignored:

```text
*.db
*.sqlite
*.sqlite3
*.db-shm
*.db-wal
.local/
```

Production deployment should store database files outside source/public folders and protect them with appropriate filesystem/database permissions.

## Resetting the Local Development Database

If seed data, local test users, or migrations do not match the current branch, reset the local development database and reapply migrations.

From the repository root:

```bash
dotnet ef database drop --force --project .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.csproj
dotnet ef database update --project .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.csproj
```

If you are already inside the `CollaborativeSWManagementSystem` project folder, use:

```bash
dotnet ef database drop --force --project .\CollaborativeSWManagementSystem.csproj
dotnet ef database update --project .\CollaborativeSWManagementSystem.csproj
```

Warning: database reset commands delete local development/demo data. Use them only for the local development database.

## Seeded Local/Demo Test Users

After applying the current migrations, the local/demo users include:

| Username         | Password            | Legacy Account Role | Default Workspace Role |
| ---------------- | ------------------- | ------------------- | ---------------------- |
| admin            | Admin123!           | Admin               | Owner                  |
| member           | Member123!          | Member              | Member                 |
| workspace-owner  | Owner123!           | Member              | Owner                  |
| workspace-admin  | WorkspaceAdmin123!  | Member              | Admin                  |
| workspace-coder  | Coder123!           | Member              | Coder                  |
| workspace-member | WorkspaceMember123! | Member              | Member                 |

These credentials are intended only for local development/demo use.

The legacy account role is retained for compatibility with older seed/authentication data. Workspace-specific permissions should use selected workspace membership roles from `WorkspaceMembership.Role`.

## Password and Security Notes

Stored passwords are hashed, not stored as plaintext.

The project uses password hashing for authentication. Documentation should use the term password hashing rather than password encryption.

Implemented account/password behavior includes:

* hashed password verification during login;
* shared password requirements for new passwords;
* authenticated change-password flow;
* current-password verification before password change;
* forced password change for temporary/admin-created/reset passwords;
* Owner/Admin password reset flow where allowed by selected-workspace role hierarchy;
* safe forgot-password request feedback without claiming email recovery is implemented.

Seeded/demo credentials are for local development/demo use only and should not be reused for production.

## Running Automated Tests and Reports

Run the normal automated unit/integration test suite with:

```bash
dotnet test .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.sln --filter "Category!=SystemSmoke"
```

To generate a TRX test result file:

```bash
dotnet test .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.sln --filter "Category!=SystemSmoke" --logger "trx;LogFileName=csms-unit-integration.trx" --results-directory .\TestEvidence\UnitIntegration
```

Playwright browser/system smoke tests are opt-in and are documented in the next section.

If coverage is needed and the project has the coverage collector/report tooling available, coverage can be generated with:

```bash
dotnet test .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.sln --filter "Category!=SystemSmoke" --collect:"XPlat Code Coverage" --results-directory .\TestEvidence\CoverageRaw
```

Readable coverage reports can be generated with ReportGenerator if it is installed:

```bash
reportgenerator -reports:".\TestEvidence\CoverageRaw\**\coverage.cobertura.xml" -targetdir:".\TestEvidence\CoverageReport" -reporttypes:"Html;MarkdownSummary;TextSummary"
```

Generated local test evidence folders are development artifacts and should not be committed unless the team intentionally decides to store specific evidence files.

## Running Playwright Smoke Tests

The CSMS Playwright smoke tests are browser/system tests. They open the real MVC application in a browser, so the app must be running locally before the tests start.

These tests are opt-in. A normal `dotnet test` run may skip them unless `CSMS_RUN_PLAYWRIGHT_SMOKE=true` is set. Skipped Playwright tests should not be counted as executed smoke-test evidence.

Use two terminals:

Terminal 1 keeps the MVC app running.

Terminal 2 installs Playwright Chromium if needed and runs the smoke tests against the running app.

Open both terminals in the `CollaborativeSWManagementSystem` main project folder:

```text
path\to\Collaborative-SW-Management-System\CollaborativeSWManagementSystem
```

### Terminal 1 — run the MVC app

```bash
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

```bash
dotnet build ..\CollaborativeSWManagementSystem.Tests\CollaborativeSWManagementSystem.Tests.csproj
```

```powershell
powershell -ExecutionPolicy Bypass -File ..\CollaborativeSWManagementSystem.Tests\bin\Debug\net8.0\playwright.ps1 install chromium
```

```powershell
$env:CSMS_RUN_PLAYWRIGHT_SMOKE="true"
$env:CSMS_BASE_URL="http://localhost:5292"
```

```bash
dotnet test ..\CollaborativeSWManagementSystem.Tests\CollaborativeSWManagementSystem.Tests.csproj --filter "Category=SystemSmoke" --logger "trx;LogFileName=CSMS-148-playwright-smoke.trx" --results-directory ..\CollaborativeSWManagementSystem.Tests\TestResults
```

Expected result:

The SystemSmoke tests should pass with 0 failed tests.

The exact number of smoke tests may change as Sprint 6 regression coverage is updated. Skipped Playwright tests should not be counted as executed browser evidence.

After the tests finish, stop the app in Terminal 1 with Ctrl + C.

Generated smoke-test evidence is written under:

```text
CollaborativeSWManagementSystem.Tests/TestResults/
```

## GitHub Actions Verification

The repository includes GitHub Actions verification for restore/build/test checks.

The workflow is intended to verify:

* dependency restore;
* solution build;
* unit/integration tests;
* Playwright browser smoke tests where configured;
* generated test artifacts where configured;
* repository safety checks for committed local SQLite/database files.

GitHub Actions evidence should be used together with the Sprint 6 testing evidence and traceability documentation. The README only gives the practical command/setup reference and should not duplicate the full Confluence testing evidence page.

## Branch Naming Rule

Use one branch per ticket in the following format:

```text
surname/type/ticket-id/short-description
```

Where:

* surname = your surname
* type = task or story
* ticket-id = Jira ticket key, for example CSMS-116
* short-description = short hyphenated description/title of the work

### Examples

```text
rackauskas/task/CSMS-116/update-readme-sprint-5-status
ryzhenkov/story/CSMS-102/render-workspace-switcher
loda/task/CSMS-119/create-workspace-membership-migration
rajagopalan/story/CSMS-107/hash-stored-passwords
mshvidobadze/story/CSMS-111/switch-selected-workspace
```

## Team Workflow

Each person is responsible for creating and/or updating their own Jira tickets.

Every coding ticket should be implemented on its own fresh Git branch.

When the work is ready, it should be pushed to GitHub and submitted through a pull request.

Pull requests to main require review before merging.

Review conversations must be resolved before merging.

If new commits are pushed to a pull request, stale approvals are dismissed and the pull request must be reviewed again.

Before a coding ticket is marked done, the related code must be reviewed by at least two teammates and merged into main.

Pull requests should be checked against the related Jira description and acceptance criteria before approval.

State-changing flows should be checked for server-side permission/scoping enforcement, not only UI visibility.

Jira tickets should be updated when work starts and when it is finished.

Ticket descriptions and acceptance criteria should be written clearly and in enough detail so expectations are understandable to teammates.

Ticket scope should be checked against the full current sprint ticket list to reduce overlap with neighboring tickets.

Merged task/story branches may be deleted after merge.

Backup branches are created only when needed for safety or larger milestones.

## Code Ownership

A CODEOWNERS file is configured for the repository so code owner review can be enforced for pull requests when needed.
