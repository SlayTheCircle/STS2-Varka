namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class WelcomingStancePower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Attack || VarkaTurnHistory.Before(play, CardType.Attack) != 0) return;
        var targets = play.Target is not null ? new[] { play.Target } : play.Card.TargetType == TargetType.AllEnemies ? CombatState!.HittableEnemies.ToArray() : Array.Empty<Creature>();
        foreach (var target in targets.Where(t => t.IsAlive)) await PowerCmd.Apply<WeakPower>(context, target, Amount, Owner, null);
    }
}
