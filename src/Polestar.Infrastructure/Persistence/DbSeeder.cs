using Microsoft.EntityFrameworkCore;
using Polestar.Application.Auth;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;

namespace Polestar.Infrastructure.Persistence;

/// <summary>Lägger in fiktiva konton och ärenden första gången databasen används.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(
        PolestarDbContext db, IPasswordService passwords, string? password, CancellationToken cancellationToken = default)
    {
        if (await db.Users.AnyAsync(cancellationToken)) return;

        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Ange lösenordet för testkontona i inställningen Seed:Password.");

        var advisorRole = new Role { Name = RoleNames.Serviceradgivare };
        var handlerRole = new Role { Name = RoleNames.Handlaggare };
        var leaderRole = new Role { Name = RoleNames.Teamledare };
        var workshopA = new Workshop { Name = "Verkstad A" };
        var workshopB = new Workshop { Name = "Verkstad B" };

        User CreateUser(string name, string email, Role role, Workshop? workshop = null)
        {
            var user = new User { Name = name, Email = email, PasswordHash = "", Role = role, Workshop = workshop };
            user.PasswordHash = passwords.Hash(user, password);
            return user;
        }

        var advisorA = CreateUser("Servicerådgivare A", "radgivare.a@example.com", advisorRole, workshopA);
        var advisorB = CreateUser("Servicerådgivare B", "radgivare.b@example.com", advisorRole, workshopB);
        var handler = CreateUser("Handläggare A", "handlaggare@example.com", handlerRole);
        var leader = CreateUser("Teamledare A", "teamledare@example.com", leaderRole);
        db.Users.AddRange(advisorA, advisorB, handler, leader);

        var now = DateTime.UtcNow;
        db.WarrantyCases.AddRange(
            CreateCase(advisorA, "TEST-VIN-001", CaseTypes.Garanti, CaseStatuses.Inskickat, 12_000m, true, now.AddDays(-2)),
            CreateCase(advisorB, "TEST-VIN-002", CaseTypes.Goodwill, CaseStatuses.Inskickat, 25_000m, false, now.AddDays(-1)),
            CreateCase(advisorA, "TEST-VIN-003", CaseTypes.Garanti, CaseStatuses.Utkast, 8_000m, false, now),
            CreateCase(advisorB, "TEST-VIN-004", CaseTypes.Goodwill, CaseStatuses.Utkast, 6_000m, false, now));

        await db.SaveChangesAsync(cancellationToken);
    }

    private static WarrantyCase CreateCase(
        User advisor, string vin, string type, string status, decimal cost, bool atWorkshop, DateTime createdAt)
    {
        var isDraft = status == CaseStatuses.Utkast;
        var warrantyCase = new WarrantyCase
        {
            Workshop = advisor.Workshop!,
            CreatedBy = advisor,
            VIN = vin,
            VehicleModel = "Testmodell",
            FirstRegistrationDate = createdAt.Date.AddYears(-3),
            Mileage = 45_000,
            FaultDescription = "Fiktiv felbeskrivning",
            EstimatedCost = cost,
            RequestedType = type,
            Status = status,
            VehicleAtWorkshop = atWorkshop,
            CreatedAt = createdAt,
            SubmittedAt = isDraft ? null : createdAt
        };
        if (!isDraft)
            warrantyCase.History.Add(new CaseHistory
            {
                User = advisor, PreviousStatus = CaseStatuses.Utkast, NewStatus = status,
                Description = "Ärende inskickat", CreatedAt = createdAt
            });
        return warrantyCase;
    }
}
