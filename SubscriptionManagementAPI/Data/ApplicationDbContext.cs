using Microsoft.EntityFrameworkCore;
using SubscriptionManagementAPI.Models;
using System.Text.Json;

namespace SubscriptionManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // SubscriptionPlan configuration
            modelBuilder.Entity<SubscriptionPlan>(entity =>
            {
                entity.Property(e => e.Price).HasPrecision(18, 2);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // UserSubscription configuration
            modelBuilder.Entity<UserSubscription>(entity =>
            {
                entity.HasOne(d => d.User)
                    .WithMany(p => p.UserSubscriptions)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.SubscriptionPlan)
                    .WithMany(p => p.UserSubscriptions)
                    .HasForeignKey(d => d.SubscriptionPlanId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // Payment configuration
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Payments)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.UserSubscription)
                    .WithMany(p => p.Payments)
                    .HasForeignKey(d => d.UserSubscriptionId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed subscription plans
            var basicFeatures = JsonSerializer.Serialize(new List<string>
            {
                "5 Projects",
                "10GB Storage",
                "Email Support",
                "Basic Analytics"
            });

            var proFeatures = JsonSerializer.Serialize(new List<string>
            {
                "25 Projects",
                "100GB Storage",
                "Priority Support",
                "Advanced Analytics",
                "API Access",
                "Custom Integrations"
            });

            var enterpriseFeatures = JsonSerializer.Serialize(new List<string>
            {
                "Unlimited Projects",
                "1TB Storage",
                "24/7 Phone Support",
                "Enterprise Analytics",
                "Full API Access",
                "Custom Integrations",
                "SSO Integration",
                "Dedicated Account Manager"
            });

            modelBuilder.Entity<SubscriptionPlan>().HasData(
                new SubscriptionPlan
                {
                    Id = 1,
                    Name = "Basic Plan",
                    Description = "Perfect for individuals and small teams getting started",
                    Price = 9.99m,
                    DurationInDays = 30,
                    Features = basicFeatures,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new SubscriptionPlan
                {
                    Id = 2,
                    Name = "Pro Plan",
                    Description = "Ideal for growing teams and businesses",
                    Price = 29.99m,
                    DurationInDays = 30,
                    Features = proFeatures,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new SubscriptionPlan
                {
                    Id = 3,
                    Name = "Enterprise Plan",
                    Description = "For large organizations with advanced needs",
                    Price = 99.99m,
                    DurationInDays = 30,
                    Features = enterpriseFeatures,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );

            // Seed admin user
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = Enums.UserRole.Admin,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );
        }
    }
}
