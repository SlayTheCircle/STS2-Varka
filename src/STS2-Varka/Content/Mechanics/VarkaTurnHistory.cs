namespace VarkaMod.Content.Mechanics;

/// <summary>Use the engine's play snapshots, including replay and resolved energy cost.</summary>
internal static class VarkaTurnHistory
{
    public static IEnumerable<CardPlay> Plays(Player player) => CombatManager.Instance.History.CardPlaysStarted
        .Where(e => e.Actor == player.Creature && e.HappenedThisTurn(player.Creature.CombatState)).Select(e => e.CardPlay);
    public static int Before(CardPlay play, CardType type) => Plays(play.GetPlayer())
        .TakeWhile(p => p != play).Count(p => p.Card.Type == type);
    public static bool CostlyAttackBefore(CardPlay play) => Plays(play.GetPlayer()).TakeWhile(p => p != play)
        .Any(p => p.Card.Type == CardType.Attack && p.Resources.EnergyValue >= 2);
}
