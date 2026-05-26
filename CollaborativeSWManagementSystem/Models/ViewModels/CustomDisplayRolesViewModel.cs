using System.Collections.Generic;
using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Models.ViewModels
{
    public class CustomDisplayRolesViewModel
    {
        public int WorkspaceId { get; set; }

        public string WorkspaceName { get; set; } = string.Empty;

        public WorkspaceRole? SelectedWorkspaceRole { get; set; }

        public List<CustomDisplayRoleViewModel> CustomRoles { get; set; } = new();

        public List<CustomDisplayRoleMemberViewModel> Members { get; set; } = new();
    }

    public class CustomDisplayRoleViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ColorHex { get; set; } = string.Empty;

        public string TextColorHex { get; set; } = string.Empty;

        public int AssignedMemberCount { get; set; }
    }

    public class CustomDisplayRoleMemberViewModel
    {
        public int MembershipId { get; set; }

        public string Username { get; set; } = string.Empty;

        public WorkspaceRole BuiltInRole { get; set; }

        public int? CustomDisplayRoleId { get; set; }

        public string CustomDisplayRoleName { get; set; } = string.Empty;

        public string CustomDisplayRoleColorHex { get; set; } = string.Empty;

        public string CustomDisplayRoleTextColorHex { get; set; } = string.Empty;

        public string DisplayRoleName =>
            string.IsNullOrWhiteSpace(CustomDisplayRoleName)
                ? "Member-level display"
                : CustomDisplayRoleName;
    }
}
