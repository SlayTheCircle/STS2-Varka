namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class AttackDiscountPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner.Creature != Owner || card.Type != CardType.Attack || card.EnergyCost.CostsX || card.Pile?.Type is not (PileType.Hand or PileType.Play)) return false;
        modifiedCost = Math.Max(0, originalCost - 1);
        return true;
    }
    public override async Task BeforeCardPlayed(CardPlay play)
    {
        if (play.GetPlayer()?.Creature == Owner && play.Card.Type == CardType.Attack) await PowerCmd.Decrement(this);
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
