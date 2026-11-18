namespace VarkaMod.Content.Cards;

/// <summary>霜锋破阵：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class FrostbreakAssault : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(6m, ValueProp.Move), new DynamicVar("PerHit", 5m) };

    public FrostbreakAssault() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitCount(2).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        decimal loss = Math.Floor(Owner.Creature.Block / 2m);
        await BlockCommands.Lose(context, Owner.Creature, loss, Owner.Creature);
        int extraHits = (int)(loss / DynamicVars["PerHit"].IntValue);
        if (extraHits > 0)
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitCount(extraHits).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["PerHit"].UpgradeValueBy(-1m);
    }
}
