using Polestar.Domain.Entities;

namespace Polestar.Application.Auth;

public interface IUserRepository
{
    /// <summary>Hämtar användaren med roll och verkstad, eller null om kontot saknas.</summary>
    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken);
}
