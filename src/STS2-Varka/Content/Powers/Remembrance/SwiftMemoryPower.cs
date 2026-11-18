namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class SwiftMemoryPower : RemembrancePower
{
    private int _weakGiven;

    public override MemoryKind Kind => MemoryKind.Swift;

    public override async Task ApplyPositiveEffect(PlayerChoiceContext context, Player player, CardModel? source)
        => await Remembrance.ApplyPositiveEffect(context, player, MemoryKind.Swift, source);

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner.Player) return;
        int before = Owner.GetPowerAmount<WeakPower>();
        await PowerCmd.Apply<WeakPower>(context, Owner, 1, Owner, null);
        _weakGiven += Math.Max(Owner.GetPowerAmount<WeakPower>() - before, 0);
        await ApplyPositiveEffect(context, player, null);
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power.Owner == Owner && power is WeakPower && amount < 0)
            _weakGiven = Math.Max(_weakGiven + (int)amount, 0);
        return Task.CompletedTask;
    }

    public override async Task AfterRemoved(Creature oldOwner)
    {
        int weak = Math.Min(_weakGiven, oldOwner.GetPowerAmount<WeakPower>());
        if (weak > 0) await PowerCmd.Apply<WeakPower>(new ThrowingPlayerChoiceContext(), oldOwner, -weak, oldOwner, null);
    }
}
