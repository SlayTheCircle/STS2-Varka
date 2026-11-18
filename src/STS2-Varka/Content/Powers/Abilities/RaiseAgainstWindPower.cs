namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class RaiseAgainstWindPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeCardPlayed(CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Attack || VarkaTurnHistory.Before(play, CardType.Attack) != 0) return;
        if (Owner.HasPower<VulnerablePower>() || Owner.HasPower<WeakPower>())
            await PowerCmd.Apply<AdverseWindStrengthPower>(new ThrowingPlayerChoiceContext(), Owner, Amount, Owner, null);
    }
}
