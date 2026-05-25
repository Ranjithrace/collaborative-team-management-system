# CSMS-166 Legacy Global User.Role Review

## Decision

The physical `User.Role` database/model field is intentionally retained for final-sprint compatibility.

Removing the column at this stage would require risky migration, seed-data, authentication, and documentation changes. CSMS-166 therefore treats the field as deprecated legacy compatibility, not as a workspace-permission source of truth.

## Source of truth for workspace permissions

Workspace-specific permission decisions must use:

- `WorkspaceMembership.Role`
- selected-workspace role context
- `WorkspacePermissionRules`

This applies to:

- workspace switching and selected-workspace context
- channel create/rename/delete
- workspace member management
- workspace access request management
- workspace rename/delete
- message moderation/delete permissions
- Owner/Admin password reset permissions

## Remaining legacy global role usage

### `Data/Entities/User.Role`

Retained for compatibility with older seed/demo users and existing database shape.

It must not be used for workspace-specific permission decisions.

### `Models/Auth/AuthenticationUserRecord.Role`

Retained only so authentication can still project the old value for compatibility/fallback display when no selected workspace context exists.

It must not be used for workspace-specific permission decisions.

### `Models/Auth/AuthenticatedUserSession`

The authenticated session no longer stores the legacy global role. This reduces the risk of future code accidentally using a session global role as permission source of truth.

### Layout/header display

The layout prefers `ViewData["SelectedWorkspaceRole"]` and displays it as `Workspace role`.

Only when no selected-workspace role exists, the layout may display the legacy account role as `Legacy account role`.

This prevents users such as `workspace-owner` or `workspace-admin` from appearing only as global `Member` when workspace context is available.

### Seed data and tests

Existing seeded/demo users still keep their legacy global roles for compatibility. Tests may still assert those values exist, but workspace role behavior must be tested through workspace memberships.

## Verification checklist

- Code review confirms workspace-specific permission paths use selected-workspace role, not global `User.Role`.
- Build succeeds.
- Non-SystemSmoke tests pass.
- Login/logout still works.
- Workspace role display shows selected-workspace role when available.
- Owner/Admin workspace actions still work through selected-workspace role.
- Member/Coder users remain blocked from privileged workspace actions.
