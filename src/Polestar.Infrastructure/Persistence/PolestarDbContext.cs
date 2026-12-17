using Microsoft.EntityFrameworkCore;
using Polestar.Domain.Entities;

namespace Polestar.Infrastructure.Persistence;

public sealed class PolestarDbContext(DbContextOptions<PolestarDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<WarrantyCase> WarrantyCases => Set<WarrantyCase>();
    public DbSet<Decision> Decisions => Set<Decision>();
    public DbSet<CaseHistory> CaseHistory => Set<CaseHistory>();
    public DbSet<CaseComment> CaseComments => Set<CaseComment>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<User>().HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<User>().HasOne(x => x.Workshop).WithMany(x => x.Users).HasForeignKey(x => x.WorkshopId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WarrantyCase>().Property(x => x.EstimatedCost).HasPrecision(18, 2);
        // Hindrar att två användare samtidigt skickar in eller tar samma ärende.
        modelBuilder.Entity<WarrantyCase>().Property(x => x.Status).IsConcurrencyToken();
        modelBuilder.Entity<WarrantyCase>().Property(x => x.AssignedHandlerId).IsConcurrencyToken();
        modelBuilder.Entity<WarrantyCase>().HasOne(x => x.Workshop).WithMany().HasForeignKey(x => x.WorkshopId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<WarrantyCase>().HasOne(x => x.CreatedBy).WithMany().HasForeignKey(x => x.CreatedById).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<WarrantyCase>().HasOne(x => x.AssignedHandler).WithMany().HasForeignKey(x => x.AssignedHandlerId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Decision>().Property(x => x.ApprovedAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Decision>().HasOne(x => x.WarrantyCase).WithMany(x => x.Decisions).HasForeignKey(x => x.WarrantyCaseId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Decision>().HasOne(x => x.DecidedBy).WithMany().HasForeignKey(x => x.DecidedById).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Decision>().HasOne(x => x.ApprovedBy).WithMany().HasForeignKey(x => x.ApprovedById).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CaseComment>().HasOne(x => x.WarrantyCase).WithMany().HasForeignKey(x => x.WarrantyCaseId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CaseComment>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CaseHistory>().HasOne(x => x.WarrantyCase).WithMany(x => x.History).HasForeignKey(x => x.WarrantyCaseId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CaseHistory>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
