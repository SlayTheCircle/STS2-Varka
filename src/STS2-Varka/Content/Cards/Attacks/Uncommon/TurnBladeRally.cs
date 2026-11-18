namespace VarkaMod.Content.Cards;

/// <summary>回锋整阵：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class TurnBladeRally : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(18m, ValueProp.Move), new BlockVar(12m, ValueProp.Move), new CardsVar(2) };
    public override bool GainsBlock => true;

    public TurnBladeRally() : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(4m);
        DynamicVars["Block"].UpgradeValueBy(4m);
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
