namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class ThornSpearPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private List<(int Damage, int Turns)> _bursts = new();
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _bursts = new List<(int Damage, int Turns)>(_bursts);
    }
    public static async Task Give(PlayerChoiceContext context, Player player, int damage, int turns, CardModel source)
    {
        var power = player.Creature.GetPower<ThornSpearPower>()
            ?? await PowerCmd.Apply<ThornSpearPower>(context, player.Creature, 1, player.Creature, source);
        power?._bursts.Add((damage, turns));
    }
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        var bursts = _bursts.ToArray();
        _bursts.Clear();
        foreach (var burst in bursts)
        {
            await CreatureCmd.Damage(context, CombatState!.HittableEnemies, burst.Damage, ValueProp.Unpowered, Owner);
            if (burst.Turns > 1) _bursts.Add((burst.Damage, burst.Turns - 1));
        }
        if (_bursts.Count == 0) await PowerCmd.Remove(this);
    }
}
