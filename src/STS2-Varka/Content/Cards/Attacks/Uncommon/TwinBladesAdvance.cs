namespace VarkaMod.Content.Cards;

/// <summary>双锋开路：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class TwinBladesAdvance : VarkaCardBase
{
    private CardPlay? _resolvingPlay;
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(5m, ValueProp.Move), new BlockVar(3m, ValueProp.Move) };
    public override bool GainsBlock => true;
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? source)
    {
        if (source != this || dealer != Owner.Creature || !props.IsPoweredAttack() || result.UnblockedDamage <= 0) return;
        foreach (var ally in CombatState!.Players.Where(p => p != Owner && p.Creature.IsAlive))
            await CreatureCmd.GainBlock(ally.Creature, DynamicVars.Block, _resolvingPlay);
    }
    public TwinBladesAdvance() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        CardPlay? previous = _resolvingPlay;
        _resolvingPlay = play;
        try
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitCount(2).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        }
        finally { _resolvingPlay = previous; }
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Block"].UpgradeValueBy(1m);
    }
}
