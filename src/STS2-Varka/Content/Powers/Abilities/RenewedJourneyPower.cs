namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class RenewedJourneyPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _lastDrawTurn = -1;

    public override Task AfterCardDrawn(PlayerChoiceContext context, CardModel card, bool fromHandDraw)
    {
        if (fromHandDraw || card.Owner.Creature != Owner) return Task.CompletedTask;

        int turn = card.Owner.PlayerCombatState!.TurnNumber;
        if (_lastDrawTurn == turn) return Task.CompletedTask;
        _lastDrawTurn = turn;

        int cost = card.EnergyCost.GetWithModifiers(CostModifiers.All);
        return cost > 0 ? CreatureCmd.Heal(Owner, cost * Amount) : Task.CompletedTask;
    }
}
