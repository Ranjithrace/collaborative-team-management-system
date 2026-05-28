using CollaborativeSWManagementSystem.Data.Entities;
using ChannelConstraints = CollaborativeSWManagementSystem.Models.ChannelConstraints;
using MessageConstraints = CollaborativeSWManagementSystem.Models.MessageConstraints;
using WorkspaceRole = CollaborativeSWManagementSystem.Models.WorkspaceRole;
using WorkspaceAccessRequestStatus = CollaborativeSWManagementSystem.Models.WorkspaceAccessRequestStatus;
using Microsoft.EntityFrameworkCore;

namespace CollaborativeSWManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Channel> Channels => Set<Channel>();

        public DbSet<Message> Messages => Set<Message>();

        public DbSet<Workspace> Workspaces => Set<Workspace>();

        public DbSet<WorkspaceMembership> WorkspaceMemberships => Set<WorkspaceMembership>();

        public DbSet<WorkspaceAccessRequest> WorkspaceAccessRequests => Set<WorkspaceAccessRequest>();

        public DbSet<FileAttachment> FileAttachments => Set<FileAttachment>();

        public DbSet<CustomWorkspaceDisplayRole> CustomWorkspaceDisplayRoles => Set<CustomWorkspaceDisplayRole>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(user => user.Id);

                entity.Property(user => user.Username)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(user => user.Username)
                    .IsUnique();

                entity.Property(user => user.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(user => user.Role)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(user => user.RequiresPasswordChange)
                    .IsRequired()
                    .HasDefaultValue(false);

                entity.Property(user => user.PasswordResetRequestedAt);


                entity.Property(user => user.ThemePreference)
                    .HasMaxLength(80);

                entity.Property(user => user.ThemeCustomColorsJson)
                    .HasMaxLength(4000);

            });

            modelBuilder.Entity<Workspace>(entity =>
            {
                entity.HasKey(workspace => workspace.Id);

                entity.Property(workspace => workspace.Name)
                    .IsRequired()
                    .HasMaxLength(100);
            });


            modelBuilder.Entity<CustomWorkspaceDisplayRole>(entity =>
            {
                entity.HasKey(role => role.Id);

                entity.Property(role => role.Name)
                    .IsRequired()
                    .HasMaxLength(CollaborativeSWManagementSystem.Models.CustomDisplayRoleRules.MaxRoleNameLength);

                entity.Property(role => role.ColorHex)
                    .IsRequired()
                    .HasMaxLength(7);

                entity.Property(role => role.CreatedAt)
                    .IsRequired();

                entity.HasIndex(role => new { role.WorkspaceId, role.Name })
                    .IsUnique();

                entity.HasOne(role => role.Workspace)
                    .WithMany(workspace => workspace.CustomDisplayRoles)
                    .HasForeignKey(role => role.WorkspaceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<WorkspaceMembership>(entity =>
            {
                entity.HasKey(membership => membership.Id);

                entity.Property(membership => membership.Role)
                    .HasConversion<string>()
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(membership => new { membership.UserId, membership.WorkspaceId })
                    .IsUnique();

                entity.HasOne(membership => membership.User)
                    .WithMany(user => user.WorkspaceMemberships)
                    .HasForeignKey(membership => membership.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(membership => membership.Workspace)
                    .WithMany(workspace => workspace.WorkspaceMemberships)
                    .HasForeignKey(membership => membership.WorkspaceId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(membership => membership.CustomDisplayRole)
                    .WithMany(role => role.WorkspaceMemberships)
                    .HasForeignKey(membership => membership.CustomDisplayRoleId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<WorkspaceAccessRequest>(entity =>
            {
                entity.HasKey(request => request.Id);

                entity.Property(request => request.Status)
                    .HasConversion<string>()
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(request => request.RequestedAt)
                    .IsRequired();

                entity.HasIndex(request => new { request.UserId, request.WorkspaceId, request.Status });

                entity.HasOne(request => request.User)
                    .WithMany(user => user.WorkspaceAccessRequests)
                    .HasForeignKey(request => request.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(request => request.Workspace)
                    .WithMany(workspace => workspace.WorkspaceAccessRequests)
                    .HasForeignKey(request => request.WorkspaceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Channel>(entity =>
            {
                entity.HasKey(channel => channel.Id);

                entity.Property(channel => channel.Name)
                    .IsRequired()
                    .HasMaxLength(ChannelConstraints.MaxChannelNameLength);

                entity.HasIndex(channel => new { channel.WorkspaceId, channel.Name })
                    .IsUnique();

                entity.HasOne(channel => channel.Workspace)
                    .WithMany(workspace => workspace.Channels)
                    .HasForeignKey(channel => channel.WorkspaceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(message => message.Id);

                entity.Property(message => message.Content)
                    .IsRequired()
                    .HasMaxLength(MessageConstraints.MaxMessageLength);

                entity.Property(message => message.CreatedAt)
                    .IsRequired();

                entity.HasIndex(message => new { message.WorkspaceId, message.ChannelId });

                entity.HasOne(message => message.Workspace)
                    .WithMany(workspace => workspace.Messages)
                    .HasForeignKey(message => message.WorkspaceId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(message => message.Channel)
                    .WithMany(channel => channel.Messages)
                    .HasForeignKey(message => message.ChannelId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(message => message.Author)
                    .WithMany(user => user.Messages)
                    .HasForeignKey(message => message.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(message => message.EditedAt);

                entity.Property(message => message.IsDeleted)
                    .IsRequired()
                    .HasDefaultValue(false);

                entity.Property(message => message.DeletedAt);
            });

            modelBuilder.Entity<FileAttachment>(entity =>
            {
                entity.HasKey(attachment => attachment.Id);

                entity.Property(attachment => attachment.OriginalFileName)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(attachment => attachment.StoredFileName)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(attachment => attachment.RelativeStoragePath)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(attachment => attachment.ContentType)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(attachment => attachment.FileSizeBytes)
                    .IsRequired();

                entity.Property(attachment => attachment.UploadedAt)
                    .IsRequired();

                entity.Property(attachment => attachment.IsDeleted)
                    .IsRequired()
                    .HasDefaultValue(false);

                entity.HasIndex(attachment => new
                {
                    attachment.WorkspaceId,
                    attachment.ChannelId,
                    attachment.MessageId
                });

                entity.HasOne(attachment => attachment.Workspace)
                    .WithMany()
                    .HasForeignKey(attachment => attachment.WorkspaceId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(attachment => attachment.Channel)
                    .WithMany()
                    .HasForeignKey(attachment => attachment.ChannelId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(attachment => attachment.Message)
                    .WithMany(message => message.FileAttachments)
                    .HasForeignKey(attachment => attachment.MessageId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(attachment => attachment.Uploader)
                    .WithMany()
                    .HasForeignKey(attachment => attachment.UploaderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}


