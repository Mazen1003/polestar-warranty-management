using Polestar.Domain.Entities;

namespace Polestar.Application.Auth;

public interface IPasswordService
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}
