namespace VarkaMod.Content.Cards;

/// <summary>剑盾交接：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class SwordShieldExchange : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(4m, ValueProp.Move), new BlockVar(4m, ValueProp.Move) };
    public override bool GainsBlock => true;

    public SwordShieldExchange() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (VarkaTurnHistory.Before(play, CardType.Skill) > 0) await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if (VarkaTurnHistory.Before(play, CardType.Attack) > 0) await CardPileCmd.Draw(context, 1, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(3m);
        DynamicVars["Block"].UpgradeValueBy(1m);
    }
}
