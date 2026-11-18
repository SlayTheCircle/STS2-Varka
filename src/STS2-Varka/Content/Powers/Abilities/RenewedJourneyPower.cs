namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class RenewedJourneyPower : VarkaPowerBase, IVarkaHealingListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task AfterVarkaHealing(PlayerChoiceContext context, Player player, int amount, bool firstThisTurn)
    {
        if (player.Creature == Owner && firstThisTurn) await CardPileCmd.Draw(context, Amount, player);
    }
}
