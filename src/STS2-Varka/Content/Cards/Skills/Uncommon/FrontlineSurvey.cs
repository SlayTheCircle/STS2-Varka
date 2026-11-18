namespace VarkaMod.Content.Cards;

/// <summary>前线测绘：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class FrontlineSurvey : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Heal", 3m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromCard<GentleMemory>() };
    public FrontlineSurvey() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<AttackDiscountPower>(context, Owner.Creature, 2, Owner.Creature, this);
        if (Remembrance.Current(Owner) == MemoryKind.Gentle)
            await PowerCmd.Apply<NextAttackHealingPower>(context, Owner.Creature, DynamicVars["Heal"].IntValue, Owner.Creature, this);
        else await CardPileCmd.AddGeneratedCardToCombat(CombatState!.CreateCard<GentleMemory>(Owner), PileType.Hand, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Heal"].UpgradeValueBy(2m);
    }
}
