namespace VarkaMod.Content.Cards;

/// <summary>重整旗鼓。初始格挡结算后再赋予本回合的回血效果。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ExcessIntoShield : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(6m, ValueProp.Move) };
    public override bool GainsBlock => true;

    public ExcessIntoShield() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<HealingShieldPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
    }
}
