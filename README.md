# Collaborative SW Management System

KTU Software Engineering project.

## Project Overview
Collaborative SW Management System is a team collaboration app project.
The project is being developed incrementally across multiple sprints.

Sprint 1 delivered the first usable MVP slice focused on basic text-based communication inside the app.

## Current Project Status
- Sprint 1 is completed.
- Sprint 2 is focused on channel management improvements, messaging quality/validation improvements, and Sprint 2 documentation/testing work.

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

## Sprint 2 Focus
Sprint 2 includes:
- creating additional text channels in the default workspace
- channel creation UI and basic channel creation flow
- channel name validation
- maximum message length validation
- remaining character count in the message composer
- fixing the CSMS-14 follow-up issue related to invalid-submit paging state
- Sprint 2 documentation, manual testing, and regression testing

## Later Scope / Not Current Focus
Planned for later sprints, not the current focus:
- additional workspace creation
- voice channels
- file management
- task board / Trello-style features
- chatbot / AI support
- notifications
- search
- advanced permissions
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
- Merged task/story branches may be deleted after merge.
- Backup branches are created only when needed for safety or larger milestones.

## Code Ownership
A `CODEOWNERS` file is configured for the repository so code owner review can be enforced for pull requests when needed.
