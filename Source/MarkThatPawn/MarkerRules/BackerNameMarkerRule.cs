using Verse;

namespace MarkThatPawn.MarkerRules;

public class BackerNameMarkerRule : MarkerRule
{
    public BackerNameMarkerRule()
    {
        RuleType = AutoRuleType.BackerName;
        SetDefaultValues();
        ApplicablePawnTypes =
        [
            MarkThatPawn.PawnType.Colonist,
            MarkThatPawn.PawnType.NonColonist,
            MarkThatPawn.PawnType.Prisoner,
            MarkThatPawn.PawnType.Enemy,
            MarkThatPawn.PawnType.Neutral
        ];
        if (ModLister.IdeologyInstalled)
        {
            ApplicablePawnTypes.Add(MarkThatPawn.PawnType.Slave);
        }
    }

    public BackerNameMarkerRule(string blob)
    {
        RuleType = AutoRuleType.BackerName;
        SetBlob(blob);
    }

    public override MarkerRule GetCopy()
    {
        return new BackerNameMarkerRule(GetBlob());
    }

    public override bool AppliesToPawn(Pawn pawn)
    {
        return base.AppliesToPawn(pawn) && MarkThatPawn.AllSolidNames.Contains(pawn.Name as NameTriple);
    }
}