namespace VarkaMod.Content.Cards;

/// <summary>临阵择机：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class QuickTactics : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(2) };

    public QuickTactics() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var selected = (await CardSelectCmd.FromHandForDiscard(context, Owner,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 0, DynamicVars.Cards.IntValue), null, this)).ToArray();
        await CardCmd.DiscardAndDraw(context, selected, selected.Length);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
