namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class FrozenLinePower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool ShouldClearBlock(Creature creature) => creature != Owner;
    public override async Task BeforeSideTurnStart(PlayerChoiceContext context, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combat)
    {
        if (participants.Contains(Owner) && Owner.Block > Amount)
            await BlockCommands.Lose(context, Owner, Owner.Block - Amount, Owner);
    }
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combat)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
