namespace VarkaMod.Content.Cards;

[RegisterCard(typeof(VarkaCardPool))]
public sealed class FlowingBlade : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
        { new DamageVar(2m, ValueProp.Move), new DynamicVar("Hits", 3m), new HealVar(3m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public FlowingBlade() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        bool gentle = Remembrance.Current(Owner) == MemoryKind.Gentle;
        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!)
            .WithHitCount(DynamicVars["Hits"].IntValue).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
        int hits = attack.Results.SelectMany(r => r).Count(r => r.UnblockedDamage > 0);
        if (gentle && hits > 0) await AttackDamageBoostPower.Give(context, Owner, hits * 2, 1, false, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1m);
    }
}
