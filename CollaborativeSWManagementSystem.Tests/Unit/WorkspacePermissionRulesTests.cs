using CollaborativeSWManagementSystem.Models;
using Xunit;

namespace CollaborativeSWManagementSystem.Tests.Unit
{
    public class WorkspacePermissionRulesTests
    {
        [Theory]
        [InlineData(WorkspaceRole.Owner, true)]
        [InlineData(WorkspaceRole.Admin, true)]
        [InlineData(WorkspaceRole.Coder, false)]
        [InlineData(WorkspaceRole.Member, false)]
        public void CanManageChannels_UsesSelectedWorkspaceRole(
            WorkspaceRole role,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanManageChannels(role);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(WorkspaceRole.Owner, true)]
        [InlineData(WorkspaceRole.Admin, true)]
        [InlineData(WorkspaceRole.Coder, false)]
        [InlineData(WorkspaceRole.Member, false)]
        public void CanManageWorkspaceMemberships_UsesSelectedWorkspaceRole(
            WorkspaceRole role,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanManageWorkspaceMemberships(role);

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
        public void CanAssignWorkspaceRole_RestrictsHighPrivilegeRolesToOwner(
            WorkspaceRole actingRole,
            WorkspaceRole roleToAssign,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanAssignWorkspaceRole(
                actingRole,
                roleToAssign);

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
        public void CanManageExistingWorkspaceMemberRole_AllowsAdminOnlyForOrdinaryRoles(
            WorkspaceRole actingRole,
            WorkspaceRole targetRole,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanManageExistingWorkspaceMemberRole(
                actingRole,
                targetRole);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(WorkspaceRole.Owner, WorkspaceRole.Owner, WorkspaceRole.Member, true)]
        [InlineData(WorkspaceRole.Owner, WorkspaceRole.Member, WorkspaceRole.Owner, true)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Member, WorkspaceRole.Coder, true)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Coder, WorkspaceRole.Member, true)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Member, WorkspaceRole.Admin, false)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Member, WorkspaceRole.Owner, false)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Admin, WorkspaceRole.Member, false)]
        [InlineData(WorkspaceRole.Admin, WorkspaceRole.Owner, WorkspaceRole.Member, false)]
        [InlineData(WorkspaceRole.Member, WorkspaceRole.Member, WorkspaceRole.Coder, false)]
        [InlineData(WorkspaceRole.Coder, WorkspaceRole.Member, WorkspaceRole.Coder, false)]
        public void CanUpdateWorkspaceMemberRole_RestrictsAdminToOrdinaryRoleChanges(
            WorkspaceRole actingRole,
            WorkspaceRole currentMemberRole,
            WorkspaceRole requestedRole,
            bool expected)
        {
            var result = WorkspacePermissionRules.CanUpdateWorkspaceMemberRole(
                actingRole,
                currentMemberRole,
                requestedRole);

            Assert.Equal(expected, result);
        }
    }
}