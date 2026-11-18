namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class NorthernOathPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner) && Owner.Block >= 10) await PowerCmd.Apply<StrengthPower>(context, Owner, Amount, Owner, null);
    }
}
