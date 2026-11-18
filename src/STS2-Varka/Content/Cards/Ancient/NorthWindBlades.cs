namespace VarkaMod.Content.Cards;

/// <summary>北风双锋：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class NorthWindBlades : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(6m, ValueProp.Move), new BlockVar(6m, ValueProp.Move) };
    public override bool GainsBlock => true;

    public NorthWindBlades() : base(1, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitCount(3).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Block"].UpgradeValueBy(6m);
    }
}
