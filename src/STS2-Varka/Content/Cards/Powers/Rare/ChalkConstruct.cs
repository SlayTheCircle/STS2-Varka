namespace VarkaMod.Content.Cards;

/// <summary>白垩构筑：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ChalkConstruct : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Block", 5m), new DynamicVar("Choices", 2m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromCard<FieryMemory>(), HoverTipFactory.FromCard<GentleMemory>(), HoverTipFactory.FromCard<SwiftMemory>(), HoverTipFactory.FromCard<ChillyMemory>() };
    public ChalkConstruct() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var power = await PowerCmd.Apply<ChalkConstructPower>(context, Owner.Creature, DynamicVars["Block"].IntValue, Owner.Creature, this);
        power?.AddChoices(DynamicVars["Choices"].IntValue);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
        DynamicVars["Choices"].UpgradeValueBy(2m);
    }
}
