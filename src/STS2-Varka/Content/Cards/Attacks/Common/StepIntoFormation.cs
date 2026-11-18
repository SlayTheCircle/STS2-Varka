namespace VarkaMod.Content.Cards;

/// <summary>踏阵前行：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class StepIntoFormation : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(7m, ValueProp.Move), new BlockVar(3m, ValueProp.Move) };
    public override bool GainsBlock => true;

    public StepIntoFormation() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Block"].UpgradeValueBy(2m);
    }
}
