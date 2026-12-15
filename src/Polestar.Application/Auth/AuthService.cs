namespace Polestar.Application.Auth;

public sealed class AuthService(IUserRepository users, IPasswordService passwords)
{
    /// <summary>
    /// Returnerar användaren om uppgifterna stämmer, annars null. Anroparen får inte veta
    /// om det var e-postadressen eller lösenordet som var fel.
    /// </summary>
    public async Task<CurrentUser?> LoginAsync(string? email, string? password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password)) return null;

        var user = await users.FindByEmailAsync(email.Trim().ToLowerInvariant(), cancellationToken);
        if (user is null || !passwords.Verify(user, password)) return null;

        return new CurrentUser(user.Id, user.Name, user.Email, user.Role.Name, user.WorkshopId, user.Workshop?.Name);
    }
}
