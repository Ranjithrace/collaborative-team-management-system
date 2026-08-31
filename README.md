# Collaborative Team Management System

A full-stack collaborative team management platform developed as a **Software Engineering team project at Kaunas University of Technology (KTU)**.

The application provides a workspace-based environment where teams can collaborate through **workspaces, channels, messages, memberships, role-based permissions, access requests, and file attachments**.

The project was developed incrementally across **six software development sprints**, following a collaborative Git/Jira workflow with feature branches, pull requests, code reviews, automated testing, and CI verification.

## 🚀 Key Features

* 🔐 User authentication with password hashing
* 👤 User registration and account management
* 🏢 Workspace creation, switching, renaming, and deletion
* 👥 Workspace membership and role management
* 🔑 Workspace-based authorization and permissions
* 📩 Workspace access requests and approval/rejection workflows
* 💬 Workspace-scoped channels and messaging
* ✏️ Message editing and deletion
* 🛡️ Owner/Admin moderation controls
* 📎 Message-linked file attachments
* 📁 Secure local file storage and download
* 🧪 Unit, integration, and Playwright browser tests
* ⚙️ GitHub Actions CI verification
* 💾 SQLite persistence using Entity Framework Core

## 🛠️ Technology Stack

| Technology                | Purpose                           |
| ------------------------- | --------------------------------- |
| **C#**                    | Application development           |
| **ASP.NET Core MVC**      | Web application framework         |
| **Entity Framework Core** | ORM and database access           |
| **SQLite**                | Local development/demo database   |
| **xUnit**                 | Unit and integration testing      |
| **Playwright**            | Browser/system testing            |
| **GitHub Actions**        | CI and automated verification     |
| **Git / GitHub**          | Version control and collaboration |
| **Visual Studio**         | Development environment           |

## 🏗️ Project Overview

The application is structured around the **Workspace** concept.

A workspace represents a team/company collaboration space. Users can belong to multiple workspaces, with their permissions determined by their role within the selected workspace.

The main collaboration hierarchy is:

**User → Workspace → Channel → Message → Attachment**

Workspace memberships provide role-based access control for workspace and channel management.

## 👨‍💻 My Contributions

I contributed to the project as part of the development team, working primarily on **authentication, account management, workspace/channel permissions, and collaboration features**.

My implemented work includes:

* Password hashing and secure password verification
* Password verification during authentication
* Authenticated user session support
* Login and logout functionality
* Admin-created user account flow
* Public user registration
* Workspace-specific permission handling
* Selected-workspace role and permission logic
* Channel management authorization
* Channel deletion flow
* Workspace rename/delete functionality
* Message and channel workspace scoping
* File upload and message-linked attachment functionality
* SQLite persistence and security cleanup

My work was developed through ticket-specific Git branches following the team's Git/Jira workflow.

## 🌱 Team Project

This project was developed collaboratively by a **five-member software engineering team**.

Development followed an iterative sprint-based workflow including:

* Jira ticket management
* Feature/story/task branches
* Pull requests
* Peer code reviews
* Merging into the main branch
* Automated testing
* GitHub Actions verification
* Sprint documentation and regression testing

The repository contains the team's development history and individual feature branches.

## 📸 Screenshots

Screenshots of the application's main workflows will be added here.

### Login

*Screenshot to be added*

### Workspace Dashboard

*Screenshot to be added*

### Channel & Messaging

*Screenshot to be added*

### Workspace Management

*Screenshot to be added*

## ▶️ Running the Project

### Requirements

* .NET SDK
* Visual Studio or another compatible IDE
* Git
* .NET Entity Framework CLI

If `dotnet-ef` is not installed:

```bash
dotnet tool install --global dotnet-ef
```

### Clone the repository

```bash
git clone https://github.com/Ranjithrace/collaborative-team-management-system.git
cd collaborative-team-management-system
```

### Restore dependencies

From the repository root:

```bash
dotnet restore .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.sln
```

### Apply database migrations

```bash
dotnet ef database update --project .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.csproj
```

### Build

```bash
dotnet build .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.sln
```

### Run

```bash
dotnet run --project .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.csproj
```

The application should be available at:

```text
http://localhost:5292/
```

## 🧪 Testing

The project includes:

* Unit tests
* Database-backed integration tests
* Playwright browser/system smoke tests
* GitHub Actions CI verification

Run the unit/integration test suite with:

```bash
dotnet test .\CollaborativeSWManagementSystem\CollaborativeSWManagementSystem.sln --filter "Category!=SystemSmoke"
```

Playwright smoke tests can be executed separately against the running application.

## 🔒 Security

The application uses **password hashing rather than plaintext password storage**.

Workspace-specific permissions are determined by the selected workspace membership role rather than relying on the legacy global account role.

Local SQLite databases and development artifacts are excluded from version control.

## 📌 Project Status

The project has completed **six development sprints**.

Sprint 6 represents the final implemented/documented project scope, including account and onboarding improvements, workspace lifecycle management, messaging and file management, automated testing, CI verification, diagrams, documentation, and demo preparation.

## 🔮 Future Scope

Potential future improvements include:

* Email-based password recovery
* Email invitations
* External authentication providers
* Cloud file storage
* Antivirus scanning for uploaded files
* Advanced file previews
* Task/project management boards
* Notifications and mentions
* Read receipts
* Advanced permission management
* Production database deployment hardening

---

**Academic Project:** Kaunas University of Technology (KTU)
**Course:** Software Engineering
**Repository:** GitHub
