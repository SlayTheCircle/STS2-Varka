namespace VarkaMod.Content.Cards;

/// <summary>蔷薇雷光：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class RoseLightning : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>() };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public RoseLightning() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        bool swift = Remembrance.Current(Owner) == MemoryKind.Swift;
        await PowerCmd.Apply<WeakPower>(context, play.Target!, 2, Owner.Creature, this);
        if (swift) await PowerCmd.Apply<VulnerablePower>(context, play.Target!, 2, Owner.Creature, this);
        else await Remembrance.Enter(context, Owner, MemoryKind.Swift, this);
    }
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
