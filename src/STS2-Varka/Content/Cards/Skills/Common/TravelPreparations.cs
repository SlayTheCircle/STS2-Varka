namespace VarkaMod.Content.Cards;

/// <summary>行前筹备：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class TravelPreparations : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(2), new DynamicVar("NextDraw", 1m) };

    public TravelPreparations() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        await PowerCmd.Apply<DrawCardsNextTurnPower>(context, Owner.Creature, DynamicVars["NextDraw"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["NextDraw"].UpgradeValueBy(1m);
    }
}
