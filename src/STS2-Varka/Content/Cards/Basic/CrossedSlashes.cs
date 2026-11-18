namespace VarkaMod.Content.Cards;

/// <summary>交错斩击：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
[RegisterArchaicToothTranscendence(typeof(NorthWindBlades))]
public sealed class CrossedSlashes : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(5m, ValueProp.Move), new DynamicVar("Hits", 2m) };

    public CrossedSlashes() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitCount(DynamicVars["Hits"].IntValue).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
    }
}
