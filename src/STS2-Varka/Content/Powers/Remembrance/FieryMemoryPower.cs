namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class FieryMemoryPower : RemembrancePower
{
    private int _strengthGiven;
    private int _vulnerableGiven;

    public override MemoryKind Kind => MemoryKind.Fiery;

    public override async Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? source)
        => await ApplyPositiveEffect(new ThrowingPlayerChoiceContext(), target.Player!, source);

    public override async Task ApplyPositiveEffect(PlayerChoiceContext context, Player player, CardModel? source)
    {
        int before = player.Creature.GetPowerAmount<StrengthPower>();
        await Remembrance.ApplyPositiveEffect(context, player, MemoryKind.Fiery, source);
        _strengthGiven += Math.Max(player.Creature.GetPowerAmount<StrengthPower>() - before, 0);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner.Player) return;
        int before = Owner.GetPowerAmount<VulnerablePower>();
        await PowerCmd.Apply<VulnerablePower>(context, Owner, 1, Owner, null);
        _vulnerableGiven += Math.Max(Owner.GetPowerAmount<VulnerablePower>() - before, 0);
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power.Owner == Owner && amount < 0)
        {
            if (power is VulnerablePower) _vulnerableGiven = Math.Max(_vulnerableGiven + (int)amount, 0);
            if (power is StrengthPower) _strengthGiven = Math.Max(_strengthGiven + (int)amount, 0);
        }
        return Task.CompletedTask;
    }

    public override async Task AfterRemoved(Creature oldOwner)
    {
        int strength = Math.Min(_strengthGiven, oldOwner.GetPowerAmount<StrengthPower>());
        int vulnerable = Math.Min(_vulnerableGiven, oldOwner.GetPowerAmount<VulnerablePower>());
        if (strength > 0) await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), oldOwner, -strength, oldOwner, null);
        if (vulnerable > 0) await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), oldOwner, -vulnerable, oldOwner, null);
    }
}
