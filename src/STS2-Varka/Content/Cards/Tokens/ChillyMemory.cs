namespace VarkaMod.Content.Cards;

[RegisterCard(typeof(VarkaCardPool))]
public sealed class ChillyMemory : VarkaCardBase
{
    public override CardPoolModel VisualCardPool => ModelDb.CardPool<MegaCrit.Sts2.Core.Models.CardPools.ColorlessCardPool>();
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Retain, CardKeyword.Exhaust };
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromPower<ChillyMemoryPower>() };
    public ChillyMemory() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
        => await Remembrance.Enter(context, Owner, MemoryKind.Chilly, this);
}
