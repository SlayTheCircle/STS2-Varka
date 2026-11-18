namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class ReserveEnergyPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _reserved;
    public override Task AfterSideTurnEndLate(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) _reserved = Math.Min(Amount, Owner.Player!.PlayerCombatState!.Energy);
        return Task.CompletedTask;
    }
    public override async Task AfterEnergyReset(Player player)
    {
        if (player.Creature != Owner) return;
        int carry = _reserved; _reserved = 0;
        // Ice Cream and equivalent effects already carried all of this energy.
        if (carry > 0 && MegaCrit.Sts2.Core.Hooks.Hook.ShouldPlayerResetEnergy(CombatState!, player)) await PlayerCmd.GainEnergy(carry, player);
    }
}
