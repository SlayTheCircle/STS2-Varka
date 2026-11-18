namespace VarkaMod.Content.Cards;

/// <summary>追风逐日：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ChaseTheWind : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("BaseDamage", 6m), new DynamicVar("GreaterDamage", 16m), new CalculationBaseVar(6m), new ExtraDamageVar(10m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => VarkaTurnHistory.Plays(card.Owner)
            .Any(p => p.Card.Type == CardType.Attack && p.Resources.EnergyValue >= 2) ? 1m : 0m) };

    public ChaseTheWind() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["BaseDamage"].UpgradeValueBy(2m);
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.ExtraDamage.UpgradeValueBy(2m);
        DynamicVars["GreaterDamage"].UpgradeValueBy(4m);
        EnergyCost.UpgradeBy(-1);
    }
}
