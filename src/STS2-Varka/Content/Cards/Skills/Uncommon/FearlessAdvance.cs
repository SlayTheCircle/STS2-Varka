namespace VarkaMod.Content.Cards;

/// <summary>无畏挺进：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class FearlessAdvance : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(8m, ValueProp.Move), new DynamicVar("Guard", 3m) };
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

    public FearlessAdvance() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if (Remembrance.Current(Owner) == MemoryKind.Fiery) await AdvanceGuardPower.Give(context, Owner, DynamicVars["Guard"].IntValue, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(1m);
        DynamicVars["Guard"].UpgradeValueBy(1m);
    }
}
