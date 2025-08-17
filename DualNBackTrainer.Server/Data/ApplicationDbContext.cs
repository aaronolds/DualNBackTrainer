using Microsoft.EntityFrameworkCore;
using DualNBackTrainer.Server.Models;

namespace DualNBackTrainer.Server.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserSettings> UserSettings { get; set; }
        public DbSet<GameSession> GameSessions { get; set; }
        public DbSet<Statistics> Statistics { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Username).IsRequired().HasMaxLength(100);
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Email).HasMaxLength(200);
                entity.Property(u => u.CreatedAt).IsRequired();
                entity.Property(u => u.LastLoginAt).IsRequired();
            });

            // Configure UserSettings entity
            modelBuilder.Entity<UserSettings>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.UserId).IsRequired();
                entity.Property(s => s.NBackLevel).IsRequired();
                entity.Property(s => s.SequenceLength).IsRequired();
                entity.Property(s => s.AudioEnabled).IsRequired();
                entity.Property(s => s.VisualEnabled).IsRequired();
                entity.Property(s => s.SpatialEnabled).IsRequired();
                entity.Property(s => s.UpdatedAt).IsRequired();

                // Foreign key relationship
                entity.HasOne(s => s.User)
                      .WithOne(u => u.Settings)
                      .HasForeignKey<UserSettings>(s => s.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure GameSession entity
            modelBuilder.Entity<GameSession>(entity =>
            {
                entity.HasKey(g => g.Id);
                entity.Property(g => g.UserId).IsRequired();
                entity.Property(g => g.NBackLevel).IsRequired();
                entity.Property(g => g.SequenceLength).IsRequired();
                entity.Property(g => g.AudioEnabled).IsRequired();
                entity.Property(g => g.VisualEnabled).IsRequired();
                entity.Property(g => g.SpatialEnabled).IsRequired();
                entity.Property(g => g.AccuracyPercentage).IsRequired();
                entity.Property(g => g.CorrectResponses).IsRequired();
                entity.Property(g => g.TotalResponses).IsRequired();
                entity.Property(g => g.Duration).IsRequired();
                entity.Property(g => g.StartedAt).IsRequired();
                entity.Property(g => g.CompletedAt).IsRequired();

                // Foreign key relationship
                entity.HasOne(g => g.User)
                      .WithMany(u => u.GameSessions)
                      .HasForeignKey(g => g.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Index for efficient queries
                entity.HasIndex(g => new { g.UserId, g.StartedAt });
            });

            // Configure Statistics entity
            modelBuilder.Entity<Statistics>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.UserId).IsRequired();
                entity.Property(s => s.TotalSessions).IsRequired();
                entity.Property(s => s.BestAccuracy).IsRequired();
                entity.Property(s => s.AverageAccuracy).IsRequired();
                entity.Property(s => s.HighestLevel).IsRequired();
                entity.Property(s => s.CurrentLevel).IsRequired();
                entity.Property(s => s.TotalPlayTime).IsRequired();
                entity.Property(s => s.LastCalculatedAt).IsRequired();

                // Foreign key relationship
                entity.HasOne(s => s.User)
                      .WithOne()
                      .HasForeignKey<Statistics>(s => s.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Unique constraint to ensure one statistics record per user
                entity.HasIndex(s => s.UserId).IsUnique();
            });
        }
    }
}