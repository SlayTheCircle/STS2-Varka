namespace VarkaMod.Content.Cards;

/// <summary>迎风进军：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class MarchIntoWind : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(7m, ValueProp.Move), new CardsVar(1) };
    public override bool GainsBlock => true;

    public MarchIntoWind() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        if (Owner.Creature.Block >= 10) await CardPileCmd.Draw(context, 1, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
