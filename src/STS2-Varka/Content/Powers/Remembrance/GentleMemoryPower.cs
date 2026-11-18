namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class GentleMemoryPower : RemembrancePower
{
    public override MemoryKind Kind => MemoryKind.Gentle;

    public override async Task ApplyPositiveEffect(PlayerChoiceContext context, Player player, CardModel? source)
        => await Remembrance.ApplyPositiveEffect(context, player, MemoryKind.Gentle, source);

    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? source)
    {
        if (dealer == Owner && !target.IsPlayer && props.IsPoweredAttack() && result.UnblockedDamage > 0)
            await ApplyPositiveEffect(context, Owner.Player!, source);
    }
}
