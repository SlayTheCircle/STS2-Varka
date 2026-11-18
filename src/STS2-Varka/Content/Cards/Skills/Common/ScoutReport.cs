namespace VarkaMod.Content.Cards;

/// <summary>侦骑报讯：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ScoutReport : VarkaCardBase
{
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

    public ScoutReport() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        bool fiery = Remembrance.Current(Owner) == MemoryKind.Fiery;
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue + (fiery ? 1 : 0), Owner);
        if (!fiery) await Remembrance.Enter(context, Owner, MemoryKind.Fiery, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
