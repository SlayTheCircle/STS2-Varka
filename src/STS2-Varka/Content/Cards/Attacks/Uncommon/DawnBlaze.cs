namespace VarkaMod.Content.Cards;

/// <summary>黎明烈刃：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class DawnBlaze : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(10m, ValueProp.Move), new DynamicVar("SecondDamage", 5m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public DawnBlaze() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        bool fiery = Remembrance.Current(Owner) == MemoryKind.Fiery;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).TargetingAllOpponents(CombatState!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (fiery) await DamageCmd.Attack(DynamicVars["SecondDamage"].BaseValue).FromCard(this, play).TargetingAllOpponents(CombatState!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        else await Remembrance.Enter(context, Owner, MemoryKind.Fiery, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(3m);
        DynamicVars["SecondDamage"].UpgradeValueBy(3m);
    }
}
