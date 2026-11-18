namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class WaveCrestPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int Growth { get; set; }
    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature == Owner && play.Card.Type == CardType.Attack)
            await PowerCmd.ModifyAmount(context, this, Growth, Owner, null);
    }
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        await CreatureCmd.Damage(context, CombatState!.HittableEnemies, Amount, ValueProp.Unpowered, Owner);
        await PowerCmd.Remove(this);
    }
}
