namespace VarkaMod.Content.Cards;

/// <summary>劈浪断流：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class SplitTheWaves : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(9m, ValueProp.Move), new DynamicVar("Strip", 6m) };

    public SplitTheWaves() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await BlockCommands.Lose(context, play.Target!, DynamicVars["Strip"].BaseValue, Owner.Creature);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Strip"].UpgradeValueBy(3m);
    }
}
