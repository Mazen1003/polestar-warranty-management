namespace Polestar.Application.Cases;

/// <summary>ApprovedAmount används bara vid Delvis godkänt.</summary>
public sealed record DecisionInput(string? CaseType, string? Outcome, decimal? ApprovedAmount, string? Motivation);

/// <summary>Text vid begäran om komplettering och vid lämnad komplettering.</summary>
public sealed record MessageInput(string? Message);
