using System;
using CollaborativeSWManagementSystem.Models;

namespace CollaborativeSWManagementSystem.Data.Entities
{
    public class WorkspaceAccessRequest
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int WorkspaceId { get; set; }

        public WorkspaceAccessRequestStatus Status { get; set; } = WorkspaceAccessRequestStatus.Pending;

        public DateTimeOffset RequestedAt { get; set; }

        public User User { get; set; } = null!;

        public Workspace Workspace { get; set; } = null!;
    }
}