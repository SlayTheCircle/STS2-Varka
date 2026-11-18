namespace VarkaMod.Content.Cards;

/// <summary>众愿成风：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class SharedWishes : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Guard", 6m), new CardsVar(1) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    public SharedWishes() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var power = await PowerCmd.Apply<SharedWishesPower>(context, Owner.Creature, DynamicVars["Guard"].IntValue, Owner.Creature, this);
        if (power is not null) power.Draw += DynamicVars.Cards.IntValue;
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Guard"].UpgradeValueBy(2m);
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
