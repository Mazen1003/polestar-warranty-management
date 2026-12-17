using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Polestar.Application.Auth;
using Polestar.Application.Cases;
using Polestar.Application.Comments;
using Polestar.Application.Statistics;
using Polestar.Infrastructure.Persistence;
using Polestar.Infrastructure.Repositories;
using Polestar.Infrastructure.Security;

namespace Polestar.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICaseRepository, CaseRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<IStatisticsRepository, StatisticsRepository>();
        return services;
    }

    public static IServiceCollection AddPostgresDatabase(this IServiceCollection services, string connectionString) =>
        services.AddDbContext<PolestarDbContext>(options => options.UseNpgsql(PostgresConnectionString.Normalize(connectionString)));
}
