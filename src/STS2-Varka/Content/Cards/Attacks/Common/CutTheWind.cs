namespace VarkaMod.Content.Cards;

/// <summary>斩风断岚：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class CutTheWind : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(12m, ValueProp.Move), new DynamicVar("Vulnerable", 2m) };

    public CutTheWind() : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await PowerCmd.Apply<VulnerablePower>(context, play.Target!, DynamicVars["Vulnerable"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Vulnerable"].UpgradeValueBy(1m);
    }
}
