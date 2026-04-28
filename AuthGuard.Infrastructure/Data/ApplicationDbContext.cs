using Microsoft.EntityFrameworkCore;
using AuthGuard.Domain.Entities;
using AuthGuard.Domain.Enums;  // ← ADD THIS LINE

namespace AuthGuard.Infrastructure.Data;
// ... rest of code

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Privilege> Privileges => Set<Privilege>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePrivilege> RolePrivileges => Set<RolePrivilege>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UserName).IsUnique();
            entity.HasIndex(e => e.UserEmail).IsUnique();
            entity.Property(e => e.UserName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.UserEmail).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.PasswordSalt).IsRequired();
            entity.Property(e => e.ProfilePhoto).HasMaxLength(500);
        });

        // Role Configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(200);
        });

        // Privilege Configuration
        modelBuilder.Entity<Privilege>(entity =>
        {
            entity.ToTable("Privileges");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Action).IsUnique();
            entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(200);
        });

        // UserRole Configuration
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRoles");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique();

            entity.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // RolePrivilege Configuration
        modelBuilder.Entity<RolePrivilege>(entity =>
        {
            entity.ToTable("RolePrivileges");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.RoleId, e.PrivilegeId }).IsUnique();

            entity.HasOne(rp => rp.Role)
                .WithMany(r => r.RolePrivileges)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rp => rp.Privilege)
                .WithMany(p => p.RolePrivileges)
                .HasForeignKey(rp => rp.PrivilegeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Global query filter for soft delete
        modelBuilder.Entity<User>().HasQueryFilter(e => e.RecordStatus != Domain.Enums.RecordStatus.Deleted);
        modelBuilder.Entity<Role>().HasQueryFilter(e => e.RecordStatus != Domain.Enums.RecordStatus.Deleted);
        modelBuilder.Entity<Privilege>().HasQueryFilter(e => e.RecordStatus != Domain.Enums.RecordStatus.Deleted);
        modelBuilder.Entity<UserRole>().HasQueryFilter(e => e.RecordStatus != Domain.Enums.RecordStatus.Deleted);
        modelBuilder.Entity<RolePrivilege>().HasQueryFilter(e => e.RecordStatus != Domain.Enums.RecordStatus.Deleted);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity &&
                       (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var entity = (BaseEntity)entry.Entity;
            entity.UpdatedAt = DateTime.UtcNow;

            if (entry.State == EntityState.Added)
            {
                entity.CreatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}