namespace VarkaMod.Content.Cards;

/// <summary>奇策制敌：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class CunningStrategy : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(8m, ValueProp.Move), new DynamicVar("Weaken", 3m), new DynamicVar("GreaterWeaken", 6m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public CunningStrategy() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        bool swift = Remembrance.Current(Owner) == MemoryKind.Swift;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await PowerCmd.Apply<CunningStrategyPower>(context, play.Target!, DynamicVars[swift ? "GreaterWeaken" : "Weaken"].IntValue, Owner.Creature, this);
        if (!swift) await Remembrance.Enter(context, Owner, MemoryKind.Swift, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Weaken"].UpgradeValueBy(2m);
        DynamicVars["GreaterWeaken"].UpgradeValueBy(3m);
    }
}
