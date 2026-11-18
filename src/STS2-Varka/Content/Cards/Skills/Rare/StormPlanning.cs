namespace VarkaMod.Content.Cards;

/// <summary>暴风筹策：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class StormPlanning : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(4) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            return result;
        }
    }

    public StormPlanning() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        await PlayerCmd.GainEnergy(3, Owner);
        await PowerCmd.Apply<NoDrawPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
