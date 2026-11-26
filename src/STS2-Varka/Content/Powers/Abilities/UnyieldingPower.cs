namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class UnyieldingPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _turn = -1;
    public override async Task AfterDamageReceived(PlayerChoiceContext context, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? source)
    {
        if (target != Owner || dealer?.Side != CombatSide.Enemy || !props.IsPoweredAttack() || result.UnblockedDamage <= 0 || _turn == Owner.Player!.PlayerCombatState!.TurnNumber) return;
        _turn = Owner.Player.PlayerCombatState.TurnNumber;
        await CreatureCmd.Heal(Owner, Amount * 3);
        await PowerCmd.Apply<EnergyNextTurnPower>(context, Owner, Amount, Owner, null);
        await PowerCmd.Apply<DrawCardsNextTurnPower>(context, Owner, Amount * 2, Owner, null);
    }
}
