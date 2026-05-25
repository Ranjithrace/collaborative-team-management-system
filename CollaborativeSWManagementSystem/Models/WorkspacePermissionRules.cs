namespace CollaborativeSWManagementSystem.Models
{
    /// <summary>
    /// Selected-workspace permission helpers.
    /// 
    /// CSMS-166:
    /// These helpers must receive roles from WorkspaceMembership.Role /
    /// selected-workspace context. They must not be called with the legacy User.Role value.
    /// </summary>
    public static class WorkspacePermissionRules
    {
        public static bool CanManageChannels(WorkspaceRole? selectedWorkspaceRole)
        {
            return selectedWorkspaceRole is WorkspaceRole.Owner or WorkspaceRole.Admin;
        }

        public static bool CanManageWorkspaceMemberships(WorkspaceRole? selectedWorkspaceRole)
        {
            return selectedWorkspaceRole is WorkspaceRole.Owner or WorkspaceRole.Admin;
        }

        public static bool IsPrivilegedWorkspaceRole(WorkspaceRole role)
        {
            return role is WorkspaceRole.Owner or WorkspaceRole.Admin;
        }

        public static bool CanAssignWorkspaceRole(WorkspaceRole? actingWorkspaceRole, WorkspaceRole roleToAssign)
        {
            return actingWorkspaceRole == WorkspaceRole.Owner ||
                   actingWorkspaceRole == WorkspaceRole.Admin &&
                   !IsPrivilegedWorkspaceRole(roleToAssign);
        }

        public static bool CanManageExistingWorkspaceMemberRole(
            WorkspaceRole? actingWorkspaceRole,
            WorkspaceRole targetMemberRole)
        {
            return actingWorkspaceRole == WorkspaceRole.Owner ||
                   actingWorkspaceRole == WorkspaceRole.Admin &&
                   !IsPrivilegedWorkspaceRole(targetMemberRole);
        }

        public static bool CanUpdateWorkspaceMemberRole(
            WorkspaceRole? actingWorkspaceRole,
            WorkspaceRole currentMemberRole,
            WorkspaceRole requestedRole)
        {
            return actingWorkspaceRole == WorkspaceRole.Owner ||
                   actingWorkspaceRole == WorkspaceRole.Admin &&
                   !IsPrivilegedWorkspaceRole(currentMemberRole) &&
                   !IsPrivilegedWorkspaceRole(requestedRole);
        }

        public static bool CanRenameWorkspace(WorkspaceRole? selectedWorkspaceRole)
        {
            return selectedWorkspaceRole is WorkspaceRole.Owner or WorkspaceRole.Admin;
        }

        public static bool CanDeleteWorkspace(WorkspaceRole? selectedWorkspaceRole)
        {
            return selectedWorkspaceRole == WorkspaceRole.Owner;
        }

        public static bool CanResetWorkspaceMemberPassword(
            WorkspaceRole? actingWorkspaceRole,
            WorkspaceRole targetWorkspaceRole)
        {
            return actingWorkspaceRole == WorkspaceRole.Owner ||
                   actingWorkspaceRole == WorkspaceRole.Admin &&
                   targetWorkspaceRole is WorkspaceRole.Member or WorkspaceRole.Coder;
        }
    }
}
