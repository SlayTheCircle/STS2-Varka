namespace VarkaMod.Content.Cards;

/// <summary>漫漫征途：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class LongJourney : VarkaCardBase, IVarkaHealingListener
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(3m, ValueProp.Move), new DynamicVar("Hits", 2m) };
    private int _energyTurn = -1;
    public Task AfterVarkaHealing(PlayerChoiceContext context, Player player, int amount, bool firstThisTurn)
    {
        if (player == Owner && IsUpgraded) EnergyCost.AddUntilPlayed(-1);
        return Task.CompletedTask;
    }
    public LongJourney() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitCount(DynamicVars["Hits"].IntValue).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        int turn = Owner.PlayerCombatState!.TurnNumber;
        if (!IsUpgraded && _energyTurn != turn && Owner.Creature.GetPower<VarkaBattleRecordPower>()?.HealedThisTurn == true)
        {
            _energyTurn = turn;
            await PlayerCmd.GainEnergy(1, Owner);
        }
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1m);
    }
}
