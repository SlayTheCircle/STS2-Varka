namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class WindAdaptationPower : VarkaPowerBase, IRemembranceListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _turn = -1;
    public async Task AfterMemoryChanged(PlayerChoiceContext context, Player player, MemoryKind previous, MemoryKind current)
    {
        if (player.Creature != Owner || _turn == player.PlayerCombatState!.TurnNumber) return;
        _turn = player.PlayerCombatState.TurnNumber;
        await CardPileCmd.Draw(context, Amount, player);
    }
}
