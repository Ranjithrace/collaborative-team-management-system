using System.Linq;
using CollaborativeSWManagementSystem.Models;
using CollaborativeSWManagementSystem.Models.Auth;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Unit
{
    [Trait("Jira", "CSMS-166")]
    [Trait("Area", "LegacyGlobalRoleCleanup")]
    public class LegacyGlobalRoleCleanupTests
    {
        [Fact]
        public void AuthenticatedUserSession_DoesNotStoreLegacyGlobalRole()
        {
            var sessionProperties = typeof(AuthenticatedUserSession)
                .GetProperties()
                .Select(property => property.Name)
                .ToList();

            Assert.DoesNotContain("Role", sessionProperties);
        }

        [Theory]
        [InlineData(WorkspaceRole.Owner, true)]
        [InlineData(WorkspaceRole.Admin, true)]
        [InlineData(WorkspaceRole.Coder, false)]
        [InlineData(WorkspaceRole.Member, false)]
        public void ChannelManagementPermissions_UseSelectedWorkspaceRole(
            WorkspaceRole selectedWorkspaceRole,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanManageChannels(selectedWorkspaceRole);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(WorkspaceRole.Owner, WorkspaceRole.Owner, true)]
        [InlineData(WorkspaceRole.Owner, WorkspaceRole.Admin, true)]
        [InlineData(WorkspaceRole.Owner, WorkspaceRole.Coder, true)]
        [InlineData(WorkspaceRole.Owner, WorkspaceRole.Member, true)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Owner, false)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Admin, false)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Coder, true)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Member, true)]
        [InlineData(WorkspaceRole.Coder, WorkspaceRole.Member, false)]
        [InlineData(WorkspaceRole.Member, WorkspaceRole.Member, false)]
        public void PasswordResetHierarchy_UsesSelectedWorkspaceRole(
            WorkspaceRole actingWorkspaceRole,
            WorkspaceRole targetWorkspaceRole,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanResetWorkspaceMemberPassword(
                actingWorkspaceRole,
                targetWorkspaceRole);

            Assert.Equal(expected, result);
        }
    }
}
