namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class FollowTheWindPower : VarkaPowerBase, IRemembranceListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _turn = -1;
    public async Task AfterMemoryChanged(PlayerChoiceContext context, Player player, MemoryKind previous, MemoryKind current)
    {
        if (player.Creature != Owner || previous == MemoryKind.None || current != MemoryKind.None
            || player.PlayerCombatState is not { } combat || _turn == combat.TurnNumber) return;
        _turn = combat.TurnNumber;
        await Remembrance.ChoosePositiveEffect(context, player, previous);
    }
}
