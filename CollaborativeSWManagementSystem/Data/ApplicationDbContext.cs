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
            });

            modelBuilder.Entity<Channel>(entity =>
            {
                entity.HasKey(channel => channel.Id);

                entity.Property(channel => channel.Name)
                    .IsRequired()
                    .HasMaxLength(ChannelConstraints.MaxChannelNameLength);

                entity.HasIndex(channel => channel.Name)
                    .IsUnique();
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
            });
        }
    }
}