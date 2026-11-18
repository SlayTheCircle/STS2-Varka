namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class FortifyArmorPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _turn = -1;
    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? source)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || result.UnblockedDamage <= 0 || target.Side == Owner.Side || _turn == Owner.Player!.PlayerCombatState!.TurnNumber) return;
        _turn = Owner.Player.PlayerCombatState.TurnNumber;
        if (Owner.Block >= 10) await PowerCmd.Apply<DexterityPower>(context, Owner, Amount, Owner, null);
        else await CreatureCmd.GainBlock(Owner, Amount * 6, ValueProp.Unpowered, null);
    }
}
