using System.Net;
using System.Net.Http.Json;
using Polestar.Application.Comments;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>US-2.7 – Kommentarer och US-1.2 – Interna anteckningar visas inte för verkstaden.</summary>
public sealed class CommentEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    private const string AdvisorA = "radgivare.a@example.com";
    private const string Handler = "handlaggare@example.com";

    [Fact]
    public async Task InternalNote_IsVisibleToPolestar_ButNotToWorkshop()
    {
        using var handler = await factory.LoginAsync(Handler);
        using var advisor = await factory.LoginAsync(AdvisorA);
        using var leader = await factory.LoginAsync("teamledare@example.com");
        var url = $"/api/cases/{await factory.CreateTakenCaseAsync(handler)}/comments";

        await advisor.PostAsJsonAsync(url, new CommentInput("Fråga från verkstaden", false));
        await handler.PostAsJsonAsync(url, new CommentInput("Svar till verkstaden", false));
        await handler.PostAsJsonAsync(url, new CommentInput("Hemlig anteckning", true));

        var forAdvisor = await advisor.GetFromJsonAsync<CommentItem[]>(url);
        var forHandler = await handler.GetFromJsonAsync<CommentItem[]>(url);
        var forLeader = await leader.GetFromJsonAsync<CommentItem[]>(url);

        Assert.Equal(new[] { "Fråga från verkstaden", "Svar till verkstaden" }, forAdvisor!.Select(c => c.Message).ToArray());
        Assert.Equal(RoleNames.Handlaggare, forAdvisor![1].UserRole);
        Assert.True(forAdvisor[1].UserName is null);
        Assert.Equal(3, forHandler!.Length);
        Assert.Equal(3, forLeader!.Length);

        // Svaret när verkstaden skriver får inte heller innehålla anteckningen.
        var response = await advisor.PostAsJsonAsync(url, new CommentInput("Tack", false));
        Assert.Equal(3, (await response.Content.ReadFromJsonAsync<CommentItem[]>())!.Length);
    }

    [Theory]
    [InlineData(AdvisorA, true, "Text", HttpStatusCode.Forbidden)]
    [InlineData("teamledare@example.com", false, "Text", HttpStatusCode.Forbidden)]
    [InlineData("radgivare.b@example.com", false, "Text", HttpStatusCode.NotFound)]
    [InlineData(AdvisorA, false, " ", HttpStatusCode.BadRequest)]
    public async Task AddComment_WhenNotAllowedOrEmpty_IsRejected(string email, bool isInternal, string message, HttpStatusCode expected)
    {
        using var handler = await factory.LoginAsync(Handler);
        var id = await factory.CreateTakenCaseAsync(handler);

        using var client = await factory.LoginAsync(email);
        var response = await client.PostAsJsonAsync($"/api/cases/{id}/comments", new CommentInput(message, isInternal));
        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Comments_FromOtherWorkshop_AreNotAccessible()
    {
        using var handler = await factory.LoginAsync(Handler);
        var id = await factory.CreateTakenCaseAsync(handler);

        using var advisorB = await factory.LoginAsync("radgivare.b@example.com");
        var response = await advisorB.GetAsync($"/api/cases/{id}/comments");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
