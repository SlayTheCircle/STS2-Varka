namespace VarkaMod.Content.Cards;

/// <summary>远征回响：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ExpeditionEcho : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(4m, ValueProp.Move), new DynamicVar("Growth", 3m), new DynamicVar("HealedGrowth", 2m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            return result;
        }
    }
    private int _bonusDamage;
    [MegaCrit.Sts2.Core.Saves.Runs.SavedProperty]
    public int BonusDamage
    {
        get => _bonusDamage;
        set { AssertMutable(); DynamicVars.Damage.BaseValue += value - _bonusDamage; _bonusDamage = value; }
    }
    protected override void AfterDowngraded() { base.AfterDowngraded(); DynamicVars.Damage.BaseValue += _bonusDamage; }
    public ExpeditionEcho() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        int increase = DynamicVars["Growth"].IntValue;
        if (Owner.Creature.GetPower<VarkaBattleRecordPower>()?.HealedInCombat == true) increase += DynamicVars["HealedGrowth"].IntValue;
        BonusDamage += increase;
        if (DeckVersion is ExpeditionEcho deck && deck != this) deck.BonusDamage += increase;
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Growth"].UpgradeValueBy(1m);
        DynamicVars["HealedGrowth"].UpgradeValueBy(1m);
    }
}
