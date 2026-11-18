namespace VarkaMod.Content.Cards;

/// <summary>北风为誓：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class BoreasOath : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(8m, ValueProp.Move) };
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    public BoreasOath() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        if (play.Target?.Player is not { } ally) return;
        await CreatureCmd.GainBlock(ally.Creature, DynamicVars.Block, play);
        switch (Remembrance.Current(Owner))
        {
            case MemoryKind.Fiery: await PowerCmd.Apply<BoreasOathStrengthPower>(context, ally.Creature, 3, Owner.Creature, this); break;
            case MemoryKind.Gentle: await CreatureCmd.Heal(ally.Creature, 4); break;
            case MemoryKind.Swift: await PlayerCmd.GainEnergy(2, ally); break;
            case MemoryKind.Chilly: await PowerCmd.Apply<BlockNextTurnPower>(context, ally.Creature, 12, Owner.Creature, this); break;
        }
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
