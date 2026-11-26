namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class HealingShieldPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        int healedPerStack = (int)(amount / 2m);
        return creature == Owner && healedPerStack > 0
            ? CreatureCmd.Heal(Owner, healedPerStack * Amount)
            : Task.CompletedTask;
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
