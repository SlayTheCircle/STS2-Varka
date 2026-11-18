namespace VarkaMod.Content.Cards;

/// <summary>冰封阵线：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class FrozenFront : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(8m, ValueProp.Move), new DynamicVar("Keep", 10m) };
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public FrozenFront() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if (Remembrance.Current(Owner) == MemoryKind.Chilly)
            await PowerCmd.Apply<FrozenLinePower>(context, Owner.Creature, DynamicVars["Keep"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(1m);
        DynamicVars["Keep"].UpgradeValueBy(5m);
    }
}
