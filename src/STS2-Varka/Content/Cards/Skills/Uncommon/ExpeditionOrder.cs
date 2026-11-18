namespace VarkaMod.Content.Cards;

/// <summary>远征号令：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ExpeditionOrder : VarkaCardBase
{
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

    public ExpeditionOrder() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        if (play.Target?.Player is not { } ally) return;
        await CardPileCmd.Draw(context, 2, ally);
        if (Owner.Creature.GetPower<VarkaBattleRecordPower>()?.MemoryChangedThisTurn == true) await PlayerCmd.GainEnergy(1, ally);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
