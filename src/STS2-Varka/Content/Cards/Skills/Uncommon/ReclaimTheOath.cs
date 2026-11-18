namespace VarkaMod.Content.Cards;

/// <summary>旧誓重拾：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ReclaimTheOath : VarkaCardBase
{
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            return result;
        }
    }

    public ReclaimTheOath() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var options = Owner.PlayerCombatState!.ExhaustPile.Cards.Where(c => c.Type == CardType.Attack).ToArray();
        if (options.Length == 0) return;
        var selected = await CardSelectCmd.FromSimpleGrid(context, options, Owner, new CardSelectorPrefs(SelectionScreenPrompt, 1));
        foreach (var chosen in selected)
        {
            await CardPileCmd.Add(chosen, PileType.Hand);
            if (!chosen.EnergyCost.CostsX) chosen.EnergyCost.AddThisTurn(-1);
        }
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
