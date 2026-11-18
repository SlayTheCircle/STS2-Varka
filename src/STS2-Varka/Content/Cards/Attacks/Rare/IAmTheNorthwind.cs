namespace VarkaMod.Content.Cards;

/// <summary>我即朔风：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class IAmTheNorthwind : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(24m, ValueProp.Move), new DynamicVar("Multiplier", 3m) };

#if MOD_GAME_0107_1
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
#else
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
#endif
        => cardSource == this && dealer == Owner.Creature && props.IsPoweredAttack()
            ? (Owner.Creature.GetPower<StrengthPower>()?.Amount ?? 0) * (DynamicVars["Multiplier"].IntValue - 1) : 0;
    public IAmTheNorthwind() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (play.Target!.HasPower<VulnerablePower>()) await CardPileCmd.Draw(context, 2, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Multiplier"].UpgradeValueBy(1m);
    }
}
