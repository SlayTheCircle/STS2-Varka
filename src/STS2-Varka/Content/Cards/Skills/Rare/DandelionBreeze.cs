namespace VarkaMod.Content.Cards;

/// <summary>狮牙南风：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class DandelionBreeze : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<DexterityPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Heal", 6m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Retain, CardKeyword.Exhaust };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public DandelionBreeze() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        MemoryKind memory = Remembrance.Current(Owner);
        await CreatureCmd.Heal(Owner.Creature, DynamicVars["Heal"].IntValue);
        switch (memory)
        {
            case MemoryKind.Fiery: await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, 2, Owner.Creature, this); break;
            case MemoryKind.Gentle: await PowerCmd.Apply<RegenPower>(context, Owner.Creature, 4, Owner.Creature, this); break;
            case MemoryKind.Swift: await PlayerCmd.GainEnergy(2, Owner); break;
            case MemoryKind.Chilly: await PowerCmd.Apply<DexterityPower>(context, Owner.Creature, 2, Owner.Creature, this); break;
        }
        await Remembrance.Enter(context, Owner, MemoryKind.None, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Heal"].UpgradeValueBy(3m);
    }
}
