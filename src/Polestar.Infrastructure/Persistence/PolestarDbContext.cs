using Microsoft.EntityFrameworkCore;
using Polestar.Domain.Entities;

namespace Polestar.Infrastructure.Persistence;

public sealed class PolestarDbContext(DbContextOptions<PolestarDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<WarrantyCase> WarrantyCases => Set<WarrantyCase>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<User>().HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<User>().HasOne(x => x.Workshop).WithMany(x => x.Users).HasForeignKey(x => x.WorkshopId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WarrantyCase>().Property(x => x.EstimatedCost).HasPrecision(18, 2);
        modelBuilder.Entity<WarrantyCase>().HasOne(x => x.Workshop).WithMany().HasForeignKey(x => x.WorkshopId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<WarrantyCase>().HasOne(x => x.CreatedBy).WithMany().HasForeignKey(x => x.CreatedById).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<WarrantyCase>().HasOne(x => x.AssignedHandler).WithMany().HasForeignKey(x => x.AssignedHandlerId).OnDelete(DeleteBehavior.Restrict);
    }
}
