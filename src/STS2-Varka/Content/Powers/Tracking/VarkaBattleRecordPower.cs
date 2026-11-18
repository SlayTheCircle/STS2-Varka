namespace VarkaMod.Content.Powers;

/// <summary>Combat-local history; independent of the starter relic and current remembrance.</summary>
[RegisterPower]
public sealed class VarkaBattleRecordPower : PowerModel
{
    private int _healedTurn = -1;
    private int _memoryTurn = -1;
    public bool HealedInCombat { get; private set; }
    public bool HealedThisTurn => _healedTurn == Owner.Player?.PlayerCombatState?.TurnNumber;
    public bool MemoryChangedThisTurn => _memoryTurn == Owner.Player?.PlayerCombatState?.TurnNumber;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override bool IsVisibleInternal => false;
    public bool RecordHealing()
    {
        bool first = !HealedThisTurn;
        _healedTurn = Owner.Player!.PlayerCombatState!.TurnNumber;
        HealedInCombat = true;
        return first;
    }
    public void RecordMemoryChange() => _memoryTurn = Owner.Player!.PlayerCombatState!.TurnNumber;
}
