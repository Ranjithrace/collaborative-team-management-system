# Collaborative SW Management System

KTU Software Engineering project.

## Project Overview
Collaborative SW Management System is a team collaboration app project.
The MVP for Sprint 1 focuses on basic text-based communication inside the app.

## Sprint 1 Scope
Sprint 1 includes:
- default workspace
- default text channels
- channel list in sidebar
- opening/switching channels
- displaying messages for the selected channel
- message input field and send button
- sending a basic message
- preventing empty message sending
- showing message author and timestamp

Out of scope for Sprint 1:
- additional workspace creation
- additional text channel creation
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

> Note: final run steps may be updated once the project skeleton is added.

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
- Each person is responsible for creating and/or updating their own Jira tickets
- Each coding ticket should use its own Git branch
- Push code to GitHub before marking work done
- For coding tasks, code must be reviewed by at least one teammate before merge
- Jira ticket should be updated when work starts and when it is finished
