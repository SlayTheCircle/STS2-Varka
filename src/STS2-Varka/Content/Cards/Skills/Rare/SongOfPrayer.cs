namespace VarkaMod.Content.Cards;

/// <summary>清歌祝祷：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class SongOfPrayer : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Heal", 4m), new DynamicVar("GreaterHeal", 7m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public SongOfPrayer() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        bool gentle = Remembrance.Current(Owner) == MemoryKind.Gentle;
        await Remembrance.Enter(context, Owner, MemoryKind.Gentle, this);
        await CreatureCmd.Heal(Owner.Creature, DynamicVars[gentle ? "GreaterHeal" : "Heal"].IntValue);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Heal"].UpgradeValueBy(2m);
        DynamicVars["GreaterHeal"].UpgradeValueBy(3m);
        EnergyCost.UpgradeBy(-1);
    }
}
