namespace VarkaMod.Content.Cards;

/// <summary>火花助阵：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class SparkSupport : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Attacks", 3m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public SparkSupport() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        bool fiery = Remembrance.Current(Owner) == MemoryKind.Fiery;
        await Remembrance.Enter(context, Owner, MemoryKind.Fiery, this);
        await AttackDamageBoostPower.Give(context, Owner, fiery ? 5 : 3, DynamicVars["Attacks"].IntValue, false, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Attacks"].UpgradeValueBy(2m);
    }
}
