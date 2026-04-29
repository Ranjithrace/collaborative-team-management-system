# Collaborative SW Management System

KTU Software Engineering project.

## Project Overview
Collaborative SW Management System is a team collaboration app project.
The project is being developed incrementally across multiple sprints.

Sprint 1 delivered the first usable MVP slice focused on basic text-based communication inside the app.
Sprint 2 extended that MVP with channel creation, channel-name validation, and messaging quality improvements.
Sprint 3 extended the MVP further with channel rename functionality and messaging stability/polish improvements.
Sprint 4 is focused on authentication and user session support, persistence/database foundation, and basic role-based channel management.

## Current Project Status
- Sprint 1 is completed.
- Sprint 2 is completed.
- Sprint 3 is completed.
- Sprint 4 is focused on authentication and user session support, persistence/database foundation, role-based channel management, and Sprint 4 documentation/testing work.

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

## Sprint 4 Focus
Sprint 4 focuses on:
- login and logout flow
- authenticated user session support
- login failure feedback and return-after-login behavior
- database models, migration, and seeded core data for users, channels, and messages
- loading channels and messages from the database
- persisting messages, channel creation, and channel rename to the database
- basic role-based channel management using authenticated user and admin/member behavior
- hiding admin-only channel-management actions from non-admin users in the UI
- Sprint 4 documentation, manual testing, and regression testing

## Later Scope / Not Current Focus
Planned for later sprints, not the current focus:
- additional workspaces
- workspace-specific ownership/admin roles
- channel delete
- file management / file upload
- search
- task board / Trello-style features
- voice channels
- more advanced permissions/access-control rules
- chatbot support (if still kept in final scope)
- etc.

## Tech / Environment
- Language: C#
- IDE: Visual Studio
- Repository: GitHub

## Basic Run Instructions
1. Clone the repository
2. Open the solution in Visual Studio
3. Build the project
4. Run the application

> Note: run/setup steps may be refined further as the project evolves in later sprints.

## Branch Naming Rule
Use one branch per ticket in the following format:

`surname/type/ticket-id/short-description`

Where:
- `surname` = your surname
- `type` = `task` or `story`
- `ticket-id` = Jira ticket key (for example `CSMS-17`)
- `short-description` = short hyphenated description/title of the work

### Examples
- `rackauskas/task/CSMS-17/create-repo-readme`
- `ryzhenkov/task/CSMS-6/dor-dod-workflow`
- `rajagopalan/story/CSMS-20/open-switch-channel`
- `loda/story/CSMS-11/send-message`
- `mshvidobadze/task/CSMS-13/seed-workspace-channels`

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


## Database Setup

Sprint 4 persistence uses EF Core with SQLite for local development.

From the `CollaborativeSWManagementSystem` project directory, apply the initial schema and seed data with:

```bash
dotnet ef database update
```

This creates the configured SQLite database and seeds baseline users, channels, and messages for local development/testing.

---

### Verification commands

Run these from the project folder:

```bash
dotnet restore
dotnet ef database update
dotnet build
```
