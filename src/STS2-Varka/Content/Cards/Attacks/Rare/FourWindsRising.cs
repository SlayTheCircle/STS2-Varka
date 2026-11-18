namespace VarkaMod.Content.Cards;

/// <summary>四风将起：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class FourWindsRising : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(8m, ValueProp.Move), new DynamicVar("ExtraHits", 3m) };
    protected override bool HasEnergyCostX => true;
    public FourWindsRising() : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        int x = ResolveEnergyXValue();
        int hits = x + (x >= 4 ? DynamicVars["ExtraHits"].IntValue : 0);
        if (hits > 0)
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitCount(hits).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(1m);
        DynamicVars["ExtraHits"].UpgradeValueBy(1m);
    }
}
