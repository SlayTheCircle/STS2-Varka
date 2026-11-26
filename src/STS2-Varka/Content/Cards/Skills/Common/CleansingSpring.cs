namespace VarkaMod.Content.Cards;

[RegisterCard(typeof(VarkaCardPool))]
public sealed class CleansingSpring : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(1) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public CleansingSpring() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        if (Remembrance.Current(Owner) == MemoryKind.Gentle)
        {
            foreach (PowerModel debuff in Owner.Creature.Powers.Where(p => p is WeakPower or VulnerablePower).ToArray())
                await PowerCmd.ModifyAmount(context, debuff, -Math.Min(1, debuff.Amount), Owner.Creature, this);
        }
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
