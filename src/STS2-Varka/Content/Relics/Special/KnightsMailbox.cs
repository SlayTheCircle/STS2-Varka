namespace VarkaMod.Content.Relics;

[RegisterRelic(typeof(VarkaRelicPool))]
public sealed class KnightsMailbox : VarkaRelicBase, IRemembranceListener
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    private int _triggeredTurn = -1;
    public override Task BeforeCombatStart() { _triggeredTurn = -1; return Task.CompletedTask; }
    protected override IEnumerable<string> RegisteredKeywordIds => new[] { VarkaKeywords.Remembrance };
    public Task AfterMemoryChanged(PlayerChoiceContext context, Player player, MemoryKind previous, MemoryKind current)
        => player == Owner && current != MemoryKind.None ? Fire(context) : Task.CompletedTask;
    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
        => play.Card.Owner == Owner && play.Card is FieryMemory or GentleMemory or SwiftMemory or ChillyMemory
            ? Fire(context) : Task.CompletedTask;
    private async Task Fire(PlayerChoiceContext context)
    {
        int turn = Owner.PlayerCombatState!.TurnNumber;
        if (_triggeredTurn == turn) return;
        _triggeredTurn = turn;
        Flash();
        await CreatureCmd.Damage(context, Owner.Creature.CombatState!.HittableEnemies, 5, ValueProp.Unpowered, Owner.Creature);
    }
}
