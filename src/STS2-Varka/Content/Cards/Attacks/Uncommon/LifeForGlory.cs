namespace VarkaMod.Content.Cards;

/// <summary>舍生忘死：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class LifeForGlory : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(3m, ValueProp.Move), new DynamicVar("Hits", 3m) };

    public LifeForGlory() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await BlockCommands.Lose(context, Owner.Creature, Owner.Creature.Block, Owner.Creature);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitCount(DynamicVars["Hits"].IntValue).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(2m);
    }
}
