namespace VarkaMod.Content.Cards;

/// <summary>破釜前行：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class DesperateAdvance : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<VulnerablePower>() };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            return result;
        }
    }

    public DesperateAdvance() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<VulnerablePower>(context, Owner.Creature, 2, Owner.Creature, this);
        await PlayerCmd.GainEnergy(2, Owner);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
