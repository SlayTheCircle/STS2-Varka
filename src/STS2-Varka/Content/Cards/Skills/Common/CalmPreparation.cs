namespace VarkaMod.Content.Cards;

/// <summary>从容整备：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class CalmPreparation : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(6m, ValueProp.Move) };
    public override bool GainsBlock => true;

    public CalmPreparation() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        var chosen = await CardSelectCmd.FromHand(context, Owner, new CardSelectorPrefs(SelectionScreenPrompt, 1), null, this);
        await CardPileCmd.Add(chosen, PileType.Draw, CardPilePosition.Top);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
    }
}
