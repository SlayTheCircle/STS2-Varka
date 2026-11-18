namespace VarkaMod.Content.Cards;

/// <summary>百战归来：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class VeteranReturn : VarkaCardBase, IVarkaHealingListener
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(16m, ValueProp.Move), new DynamicVar("HealGrowth", 3m) };
    private decimal _growth;
    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer() == Owner && play.Card.Type == CardType.Attack && VarkaTurnHistory.Before(play, CardType.Attack) == 0) Grow(1);
        return Task.CompletedTask;
    }
    public Task AfterVarkaHealing(PlayerChoiceContext context, Player player, int amount, bool firstThisTurn)
    {
        if (player == Owner && firstThisTurn) Grow(DynamicVars["HealGrowth"].IntValue);
        return Task.CompletedTask;
    }
    private void Grow(decimal amount) { _growth += amount; DynamicVars.Damage.BaseValue += amount; }
    protected override void AfterDowngraded() { base.AfterDowngraded(); DynamicVars.Damage.BaseValue += _growth; }
    public VeteranReturn() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(6m);
        DynamicVars["HealGrowth"].UpgradeValueBy(2m);
    }
}
