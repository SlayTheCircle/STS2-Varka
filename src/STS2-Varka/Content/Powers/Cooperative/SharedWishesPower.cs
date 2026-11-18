namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class SharedWishesPower : VarkaPowerBase, IRemembranceListener
{
    private int _turn = -1;
    public int Draw { get; set; }
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task AfterMemoryChanged(PlayerChoiceContext context, Player player, MemoryKind previous, MemoryKind current)
    {
        if (player.Creature != Owner || _turn == player.PlayerCombatState!.TurnNumber) return;
        _turn = player.PlayerCombatState.TurnNumber;
        foreach (var ally in CombatState!.Players.Where(p => p != player && p.Creature.IsAlive))
        {
            await CreatureCmd.GainBlock(ally.Creature, Amount, ValueProp.Unpowered, null);
            await CardPileCmd.Draw(context, Draw, ally);
        }
    }
}
