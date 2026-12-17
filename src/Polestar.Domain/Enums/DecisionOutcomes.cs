namespace Polestar.Domain.Enums;

public static class DecisionOutcomes
{
    public const string Godkant = "Godkänt";
    public const string DelvisGodkant = "Delvis godkänt";
    public const string Avslaget = "Avslaget";
    public static readonly string[] All = [Godkant, DelvisGodkant, Avslaget];
}
