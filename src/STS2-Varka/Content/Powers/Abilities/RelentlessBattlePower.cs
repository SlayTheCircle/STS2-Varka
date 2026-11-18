namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class RelentlessBattlePower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int VulnerableBonus { get; set; }
    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Attack || VarkaTurnHistory.Before(play, CardType.Attack) != 2) return;
        await PowerCmd.Apply<StrengthPower>(context, Owner, Amount + (Owner.HasPower<VulnerablePower>() ? VulnerableBonus : 0), Owner, null);
    }
}
