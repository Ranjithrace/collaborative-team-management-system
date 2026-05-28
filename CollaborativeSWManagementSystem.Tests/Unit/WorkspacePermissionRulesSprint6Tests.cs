using CollaborativeSWManagementSystem.Models;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Unit
{
    [Trait("Jira", "CSMS-154")]
    [Trait("Area", "Sprint6WorkspacePermissionRegression")]
    public class WorkspacePermissionRulesSprint6Tests
    {
        [Theory]
        [Trait("Jira", "CSMS-145")]
        [InlineData(WorkspaceRole.Owner, true)]
        [InlineData(WorkspaceRole.Admin, true)]
        [InlineData(WorkspaceRole.Coder, false)]
        [InlineData(WorkspaceRole.Member, false)]
        public void CanRenameWorkspace_AllowsOwnerAndAdminOnly(
            WorkspaceRole role,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanRenameWorkspace(role);

            Assert.Equal(expected, result);
        }

        [Theory]
        [Trait("Jira", "CSMS-145")]
        [InlineData(WorkspaceRole.Owner, true)]
        [InlineData(WorkspaceRole.Admin, false)]
        [InlineData(WorkspaceRole.Coder, false)]
        [InlineData(WorkspaceRole.Member, false)]
        public void CanDeleteWorkspace_AllowsOwnerOnly(
            WorkspaceRole role,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanDeleteWorkspace(role);

            Assert.Equal(expected, result);
        }

        [Theory]
        [Trait("Jira", "CSMS-151")]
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
        public void CanResetWorkspaceMemberPassword_UsesOwnerAdminHierarchy(
            WorkspaceRole actingRole,
            WorkspaceRole targetRole,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanResetWorkspaceMemberPassword(
                actingRole,
                targetRole);

            Assert.Equal(expected, result);
        }
    }
}