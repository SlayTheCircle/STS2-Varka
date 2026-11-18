namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class RideWindToVictoryPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Attack || play.Resources.EnergyValue < 2 || VarkaTurnHistory.CostlyAttackBefore(play)) return;
        await PlayerCmd.GainEnergy(Amount, Owner.Player!);
        await CardPileCmd.Draw(context, Amount, Owner.Player!);
    }
}
