using AuthAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Core
        public DbSet<User> Users { get; set; } = null!;

        // Enterprise-related
        public DbSet<UserLabelRole> UserLabelRoles { get; set; } = null!;
        public DbSet<EnterpriseUserRole> EnterpriseUserRoles { get; set; } = null!;
        public DbSet<Artist> Artists { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            base.OnModelCreating(modelBuilder);
        }
    }
}
