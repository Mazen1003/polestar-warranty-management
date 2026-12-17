namespace Polestar.Application.Cases;

public enum CaseOutcome { Success, NotFound, NotDraft, NotInQueue, NotAssignedToUser, WrongStatus, Invalid }

/// <summary>Errors innehåller felmeddelanden per fält när utfallet är Invalid.</summary>
public sealed record CaseResult(CaseOutcome Outcome, CaseDetails? Case = null, Dictionary<string, string[]>? Errors = null);
