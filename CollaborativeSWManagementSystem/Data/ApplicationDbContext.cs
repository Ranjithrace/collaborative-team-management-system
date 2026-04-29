using CollaborativeSWManagementSystem.Data.Entities;
using ChannelConstraints = CollaborativeSWManagementSystem.Models.ChannelConstraints;
using MessageConstraints = CollaborativeSWManagementSystem.Models.MessageConstraints;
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
                    PasswordHash = "seed-admin-password-hash-placeholder",
                    Role = "Admin"
                },
                new
                {
                    Id = 2,
                    Username = "member",
                    PasswordHash = "seed-member-password-hash-placeholder",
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
        }
    }
}