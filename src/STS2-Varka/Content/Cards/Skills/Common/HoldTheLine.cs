namespace VarkaMod.Content.Cards;

/// <summary>坚守阵线：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class HoldTheLine : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(12m, ValueProp.Move) };
    public override bool GainsBlock => true;

    public HoldTheLine() : base(2, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(4m);
    }
}
