namespace CollaborativeSWManagementSystem.Models
{
    /// <summary>
    /// Documents the intentionally retained legacy global role values.
    /// 
    /// CSMS-166:
    /// Workspace-specific permissions must use WorkspaceMembership.Role / selected-workspace role.
    /// The old User.Role column is retained only for authentication/session compatibility,
    /// old seed-data compatibility, and fallback display when no selected workspace context exists.
    /// Do not use these values for workspace, channel, membership, message moderation,
    /// workspace lifecycle, or password-reset permission decisions.
    /// </summary>
    public static class LegacyGlobalRoleCompatibility
    {
        public const string LegacyAdminRole = "Admin";
        public const string LegacyMemberRole = "Member";

        public const string DefaultNewUserRole = LegacyMemberRole;
    }
}
