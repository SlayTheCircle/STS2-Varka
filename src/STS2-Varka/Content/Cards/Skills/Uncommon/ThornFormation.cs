namespace VarkaMod.Content.Cards;

/// <summary>棘枪镇场：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ThornFormation : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("ThornDamage", 6m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public ThornFormation() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        bool chilly = Remembrance.Current(Owner) == MemoryKind.Chilly;
        await Remembrance.Enter(context, Owner, MemoryKind.Chilly, this);
        await ThornSpearPower.Give(context, Owner, DynamicVars["ThornDamage"].IntValue, chilly ? 3 : 2, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["ThornDamage"].UpgradeValueBy(3m);
    }
}
