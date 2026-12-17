using Polestar.Application.Auth;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;

namespace Polestar.Application.Cases;

/// <summary>Polestars del av flödet: handläggning, beslut och godkännande av stora belopp.</summary>
public sealed class CaseHandlingService(ICaseRepository cases)
{
    /// <summary>Belopp över gränsen kräver teamledarens godkännande. Exakt 20 000 kr gör det inte.</summary>
    public const decimal ApprovalLimit = 20_000m;

    /// <summary>Handläggaren tar ett ärende från den gemensamma kön (US-3.1).</summary>
    public async Task<CaseResult> TakeAsync(int id, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return new CaseResult(CaseOutcome.NotFound);
        if (warrantyCase.Status != CaseStatuses.Inskickat || warrantyCase.AssignedHandlerId is not null)
            return new CaseResult(CaseOutcome.NotInQueue);

        warrantyCase.AssignedHandlerId = user.Id;
        warrantyCase.ChangeStatus(warrantyCase.Status, "Handläggare har tagit ärendet", user.Id, DateTime.UtcNow);
        return await cases.SaveAsync(warrantyCase, user, CaseOutcome.NotInQueue, cancellationToken);
    }

    /// <summary>Skickar tillbaka ärendet till verkstaden (US-3.2).</summary>
    public async Task<CaseResult> RequestInformationAsync(int id, MessageInput input, CurrentUser user, CancellationToken cancellationToken)
    {
        var (warrantyCase, failure) = await FindForHandlingAsync(id, user, cancellationToken);
        if (failure is not null) return failure;

        var errors = CaseValidator.ValidateMessage(input, "Beskriv vilken information som saknas.");
        if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);

        warrantyCase!.ChangeStatus(
            CaseStatuses.BehoverMerInformation, $"Komplettering begärd: {input.Message!.Trim()}", user.Id, DateTime.UtcNow);
        return await cases.SaveAsync(warrantyCase, user, CaseOutcome.WrongStatus, cancellationToken);
    }

    /// <summary>Registrerar beslut och motivering (US-3.3). Stora belopp går vidare till teamledaren (US-3.4).</summary>
    public async Task<CaseResult> DecideAsync(int id, DecisionInput input, CurrentUser user, CancellationToken cancellationToken)
    {
        var (warrantyCase, failure) = await FindForHandlingAsync(id, user, cancellationToken);
        if (failure is not null) return failure;

        var errors = CaseValidator.ValidateDecision(input, warrantyCase!);
        if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);

        var amount = input.Outcome switch
        {
            DecisionOutcomes.Godkant => warrantyCase!.EstimatedCost!.Value,
            DecisionOutcomes.DelvisGodkant => input.ApprovedAmount!.Value,
            _ => 0m
        };
        var needsApproval = amount > ApprovalLimit;
        var now = DateTime.UtcNow;

        warrantyCase!.Decisions.Add(new Decision
        {
            DecidedById = user.Id,
            CaseType = input.CaseType!,
            Outcome = input.Outcome!,
            ApprovedAmount = amount,
            Motivation = input.Motivation!.Trim(),
            ApprovalStatus = needsApproval ? ApprovalStatuses.Vantar : ApprovalStatuses.KravsInte,
            DecidedAt = now,
            FinalizedAt = needsApproval ? null : now
        });

        // Verkstaden ser historiken, så utfallet skrivs bara ut när beslutet är slutgiltigt.
        if (needsApproval)
            warrantyCase.ChangeStatus(CaseStatuses.VantarPaTeamledare, "Beslut skickat till teamledaren för godkännande", user.Id, now);
        else
            warrantyCase.ChangeStatus(CaseStatuses.Beslutat, $"Beslut: {input.Outcome}", user.Id, now);
        return await cases.SaveAsync(warrantyCase, user, CaseOutcome.WrongStatus, cancellationToken);
    }

    /// <summary>Teamledaren godkänner eller avslår ett stort belopp (US-3.4). Handläggarens motivering ändras aldrig.</summary>
    public async Task<CaseResult> ReviewAmountAsync(int id, bool approve, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return new CaseResult(CaseOutcome.NotFound);
        if (warrantyCase.Status != CaseStatuses.VantarPaTeamledare) return new CaseResult(CaseOutcome.WrongStatus);

        var now = DateTime.UtcNow;
        var decision = warrantyCase.Decisions.Single(d => d.ApprovalStatus == ApprovalStatuses.Vantar);
        decision.ApprovedById = user.Id;
        if (approve)
        {
            decision.ApprovalStatus = ApprovalStatuses.Godkand;
            decision.FinalizedAt = now;
            warrantyCase.ChangeStatus(CaseStatuses.Beslutat, $"Teamledaren godkände beloppet. Beslut: {decision.Outcome}", user.Id, now);
        }
        else
        {
            decision.ApprovalStatus = ApprovalStatuses.Avslagen;
            warrantyCase.ChangeStatus(CaseStatuses.Inskickat, "Teamledaren avslog beloppet. Ärendet bedöms på nytt", user.Id, now);
        }
        return await cases.SaveAsync(warrantyCase, user, CaseOutcome.WrongStatus, cancellationToken);
    }

    /// <summary>Hämtar ett inskickat ärende som användaren själv har tagit.</summary>
    private async Task<(WarrantyCase? Case, CaseResult? Failure)> FindForHandlingAsync(
        int id, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return (null, new CaseResult(CaseOutcome.NotFound));
        if (warrantyCase.Status != CaseStatuses.Inskickat) return (null, new CaseResult(CaseOutcome.WrongStatus));
        if (warrantyCase.AssignedHandlerId != user.Id) return (null, new CaseResult(CaseOutcome.NotAssignedToUser));
        return (warrantyCase, null);
    }
}
