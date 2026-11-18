namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class StormFormPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Attack) return;
        int ordinal = VarkaTurnHistory.Before(play, CardType.Attack) + 1;
        await CreatureCmd.GainBlock(Owner, ordinal * Amount, ValueProp.Unpowered, null);
        if (ordinal == 3) await PlayerCmd.GainEnergy(2 * Amount, Owner.Player!);
    }
}
