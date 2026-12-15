using Microsoft.EntityFrameworkCore;
using Polestar.Application.Auth;
using Polestar.Domain.Entities;
using Polestar.Infrastructure.Persistence;

namespace Polestar.Infrastructure.Repositories;

public sealed class UserRepository(PolestarDbContext db) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking()
            .Include(u => u.Role)
            .Include(u => u.Workshop)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
}
