namespace VarkaMod.Content.Cards;

/// <summary>清泉涤尘：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class CleansingSpring : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(2) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public CleansingSpring() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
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
