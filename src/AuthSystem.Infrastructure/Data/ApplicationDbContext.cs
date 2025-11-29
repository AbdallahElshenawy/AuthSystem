using AuthSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
namespace AuthSystem.Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; } 
        public DbSet<Role> Roles { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(builder =>
            {
                // Define string properties max length for database optimization
                builder.Property(u => u.FirstName).HasMaxLength(50);
                builder.Property(u => u.LastName).HasMaxLength(50);
                builder.Property(u => u.Email).HasMaxLength(50);
                builder.Property(u => u.PasswordHash).HasMaxLength(100);

                builder.HasMany(u => u.Roles)
                .WithMany(r => r.Users);
            });
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasIndex(r => r.Name).IsUnique();
                entity.Property(r => r.Name).HasMaxLength(50);
            });

            SeedRoles(modelBuilder);
        }
        private static void SeedRoles(ModelBuilder modelBuilder)
        {
            var userId = new Guid("11111111-1111-1111-1111-111111111111");
            var adminId = new Guid("22222222-2222-2222-2222-222222222222");

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = userId, Name = "User" },
                new Role { Id = adminId, Name = "Admin" }
            );
        }

    }
}