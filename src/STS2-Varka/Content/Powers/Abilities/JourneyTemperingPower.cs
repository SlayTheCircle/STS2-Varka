namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class JourneyTemperingPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private HashSet<int> _turns = new();
    private bool _finished;
    protected override void DeepCloneFields() { base.DeepCloneFields(); _turns = new HashSet<int>(_turns); }
    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? source)
    {
        if (_finished || dealer != Owner || !props.IsPoweredAttack() || target.Side == Owner.Side || result.UnblockedDamage <= 0) return;
        _turns.Add(Owner.Player!.PlayerCombatState!.TurnNumber);
        if (_turns.Count < 3) return;
        _finished = true;
        await CreatureCmd.GainMaxHp(Owner, Amount);
    }
}
