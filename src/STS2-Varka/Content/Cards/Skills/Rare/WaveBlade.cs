namespace VarkaMod.Content.Cards;

/// <summary>浪花凝锋：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class WaveBlade : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("WaveDamage", 6m), new DynamicVar("GreaterDamage", 12m), new DynamicVar("Growth", 3m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public WaveBlade() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        bool chilly = Remembrance.Current(Owner) == MemoryKind.Chilly;
        await Remembrance.Enter(context, Owner, MemoryKind.Chilly, this);
        var wave = await PowerCmd.Apply<WaveCrestPower>(context, Owner.Creature,
            DynamicVars[chilly ? "GreaterDamage" : "WaveDamage"].IntValue, Owner.Creature, this);
        if (wave is not null) wave.Growth += DynamicVars["Growth"].IntValue;
    }
    protected override void OnUpgrade()
    {
        DynamicVars["WaveDamage"].UpgradeValueBy(1m);
        DynamicVars["GreaterDamage"].UpgradeValueBy(3m);
        DynamicVars["Growth"].UpgradeValueBy(1m);
    }
}
