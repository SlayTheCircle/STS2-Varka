namespace VarkaMod.Content.Cards;

/// <summary>烈风赴战：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class GaleAssault : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(8m, ValueProp.Move) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public GaleAssault() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card != this || Remembrance.Current(Owner) != MemoryKind.Fiery) return false;
        modifiedCost = 0;
        return true;
    }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (Remembrance.Current(Owner) == MemoryKind.Fiery)
            await PowerCmd.Apply<AttackDiscountPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(3m);
    }
}
