using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Polestar.Api.Endpoints;
using Polestar.Api.Security;
using Polestar.Application.Auth;
using Polestar.Application.Cases;
using Polestar.Domain.Enums;
using Polestar.Infrastructure;
using Polestar.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy => policy.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:5173"]).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddAuthentication(BearerTokenDefaults.AuthenticationScheme)
    .AddBearerToken(options => options.BearerTokenExpiration = TimeSpan.FromHours(8));
// Alla endpoints kräver inloggning om de inte uttryckligen är öppna.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(CaseEndpoints.WorkshopPolicy, policy => policy
        .RequireRole(RoleNames.Serviceradgivare)
        .RequireClaim(CurrentUserClaims.WorkshopId))
    .AddPolicy(CaseEndpoints.HandlerPolicy, policy => policy.RequireRole(RoleNames.Handlaggare))
    .AddPolicy(CaseEndpoints.TeamLeaderPolicy, policy => policy.RequireRole(RoleNames.Teamledare))
    .AddPolicy(CaseEndpoints.QueuePolicy, policy => policy.RequireRole(RoleNames.Handlaggare, RoleNames.Teamledare));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CaseService>();
builder.Services.AddScoped<CaseHandlingService>();
builder.Services.AddInfrastructure();
// Integrationstesterna (miljön Testing) registrerar en egen databas i minnet.
if (!builder.Environment.IsEnvironment("Testing"))
    builder.Services.AddSqlServerDatabase(builder.Configuration.GetConnectionString("Polestar")
        ?? throw new InvalidOperationException("Anslutningssträngen ConnectionStrings:Polestar saknas."));

var app = builder.Build();
app.UseExceptionHandler();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment()) app.MapOpenApi().AllowAnonymous();
app.MapGet("/api/health", () => Results.Ok(new { status = "ok", service = "Polestar.Api" })).WithName("HealthCheck").AllowAnonymous();
app.MapAuthEndpoints();
app.MapCaseEndpoints();

if (app.Configuration.GetValue<bool>("Database:InitializeOnStartup"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PolestarDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<IPasswordService>(), app.Configuration["Seed:Password"]);
}

app.Run();
public partial class Program { }
