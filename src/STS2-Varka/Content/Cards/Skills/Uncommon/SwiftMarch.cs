namespace VarkaMod.Content.Cards;

/// <summary>极速行军：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class SwiftMarch : VarkaCardBase
{

    public SwiftMarch() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var selected = await CardSelectCmd.FromHand(context, Owner, new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1), null, this);
        foreach (var chosen in selected) await CardCmd.Exhaust(context, chosen);
        await PlayerCmd.GainEnergy(2, Owner);
    }
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
