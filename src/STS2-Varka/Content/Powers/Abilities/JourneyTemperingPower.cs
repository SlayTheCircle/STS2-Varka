namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class JourneyTemperingPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _lastCountedTurn = -1;
    private int _countedTurns;

    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? source)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || target.Side == Owner.Side || result.UnblockedDamage <= 0) return;
        int turn = Owner.Player!.PlayerCombatState!.TurnNumber;
        if (_lastCountedTurn == turn) return;
        _lastCountedTurn = turn;
        if (++_countedTurns < 3) return;
        _countedTurns = 0;
        await CreatureCmd.GainMaxHp(Owner, Amount);
    }
}
