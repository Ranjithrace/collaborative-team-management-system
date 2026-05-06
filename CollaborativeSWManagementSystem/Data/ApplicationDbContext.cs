using CollaborativeSWManagementSystem.Data.Entities;
using ChannelConstraints = CollaborativeSWManagementSystem.Models.ChannelConstraints;
using MessageConstraints = CollaborativeSWManagementSystem.Models.MessageConstraints;
using WorkspaceRole = CollaborativeSWManagementSystem.Models.WorkspaceRole;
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

                entity.HasData(
                new
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "PBKDF2-SHA256$100000$mZpBGX/fvpFGxXO0qPP2fA==$+A+7PEAaEFNyLI0IB9TaByZg2Ywrzk1hi48gMCTOP2E=",
                    Role = "Admin"
                },
                new
                {
                    Id = 2,
                    Username = "member",
                    PasswordHash = "PBKDF2-SHA256$100000$2ouL1siv9U6X0QMAEg2YyQ==$QBSh8yqSeJDjPJOFqnh9Z12PwMMkU9AfLbEWVtb/m1E=",
                    Role = "Member"
                },
                new
                {
                    Id = 3,
                    Username = "workspace-admin",
                    PasswordHash = "PBKDF2-SHA256$100000$9o/xF8q8hKULT1ARDI7zJQ==$rnIU59+CNdQu8z6ZGlXnZeDj7V1omoPpepsTiNQQEpg=",
                    Role = "Member"
                },
                new
                {
                    Id = 4,
                    Username = "coder",
                    PasswordHash = "PBKDF2-SHA256$100000$z0/YSH4OsWmRMtDTHDqBVw==$NMpNq/4ukAtPbSqaNQ9d3FsCP7lkMtK+Zh0ObtRiY2o=",
                    Role = "Member"
                });
            });

            modelBuilder.Entity<Channel>(entity =>
            {
                entity.HasKey(channel => channel.Id);

                entity.Property(channel => channel.Name)
                    .IsRequired()
                    .HasMaxLength(ChannelConstraints.MaxChannelNameLength);

                entity.HasIndex(channel => channel.Name)
                    .IsUnique();

                entity.HasData(
                new
                {
                    Id = 1,
                    Name = "general"
                },
                new
                {
                    Id = 2,
                    Name = "sprint-4"
                });
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(message => message.Id);

                entity.Property(message => message.Content)
                    .IsRequired()
                    .HasMaxLength(MessageConstraints.MaxMessageLength);

                entity.Property(message => message.CreatedAt)
                    .IsRequired();

                entity.HasOne(message => message.Channel)
                    .WithMany(channel => channel.Messages)
                    .HasForeignKey(message => message.ChannelId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(message => message.Author)
                    .WithMany(user => user.Messages)
                    .HasForeignKey(message => message.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                new
                {
                    Id = 1,
                    ChannelId = 1,
                    AuthorId = 1,
                    Content = "Welcome to the CSMS workspace. Use this channel for general collaboration.",
                    CreatedAt = new DateTimeOffset(2026, 4, 29, 9, 0, 0, TimeSpan.Zero)
                },
                new
                {
                    Id = 2,
                    ChannelId = 1,
                    AuthorId = 2,
                    Content = "Seeded member message for local persistence testing.",
                    CreatedAt = new DateTimeOffset(2026, 4, 29, 9, 5, 0, TimeSpan.Zero)
                },
                new
                {
                    Id = 3,
                    ChannelId = 2,
                    AuthorId = 1,
                    Content = "Sprint 4 persistence baseline data is ready for development.",
                    CreatedAt = new DateTimeOffset(2026, 4, 29, 9, 10, 0, TimeSpan.Zero)
                });
            });

            modelBuilder.Entity<Workspace>(entity =>
            {
                entity.HasKey(workspace => workspace.Id);

                entity.Property(workspace => workspace.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasData(
                new
                {
                    Id = 1,
                    Name = "Default Workspace"
                });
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

                entity.HasData(
                new
                {
                    Id = 1,
                    UserId = 1,
                    WorkspaceId = 1,
                    Role = WorkspaceRole.Owner
                },
                new
                {
                    Id = 2,
                    UserId = 3,
                    WorkspaceId = 1,
                    Role = WorkspaceRole.Admin
                },
                new
                {
                    Id = 3,
                    UserId = 4,
                    WorkspaceId = 1,
                    Role = WorkspaceRole.Coder
                },
                new
                {
                    Id = 4,
                    UserId = 2,
                    WorkspaceId = 1,
                    Role = WorkspaceRole.Member
                });
            });
        }
    }
}