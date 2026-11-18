namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class HealingShieldPower : VarkaPowerBase, IVarkaHealingListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task AfterVarkaHealing(PlayerChoiceContext context, Player player, int amount, bool firstThisTurn)
    {
        if (player.Creature == Owner) await CreatureCmd.GainBlock(Owner, amount * Amount, ValueProp.Unpowered, null);
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
