namespace VarkaMod.Content.Cards;

/// <summary>奔狼之血：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class WolfBlood : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(18m, ValueProp.Move), new DynamicVar("MaxHp", 3m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            return result;
        }
    }
    public override bool CanBeGeneratedInCombat => false;
    public WolfBlood() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        bool fatal = play.Target!.Powers.All(p => p.ShouldOwnerDeathTriggerFatal());
        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (fatal && attack.Results.SelectMany(r => r).Any(r => r.WasTargetKilled)) await CreatureCmd.GainMaxHp(Owner.Creature, DynamicVars["MaxHp"].IntValue);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(4m);
        DynamicVars["MaxHp"].UpgradeValueBy(1m);
    }
}
