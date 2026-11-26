using VarkaMod.Content.Cards;
using VarkaMod.Content.Mechanics;

namespace Sts2Mod.Foreseer;

internal static class VarkaForecasts
{
    public static void Subscribe(string modId)
        => ForeseerCardAdapter.Subscribe(modId, card => card is FlowingBlade, Play);

    private static void Play(ForecastPlay forecast)
    {
        forecast.RequireSinglePlayWithOriginalHealth();
        // Gentle Memory creates a follow-up buff that needs its own shadow state.
        if (Remembrance.Current(forecast.Card.Owner) == MemoryKind.Gentle)
        {
            throw new ForecastUnavailable();
        }
        var owner = forecast.Card.Owner;
        if (owner.Creature.CurrentHp < owner.Creature.MaxHp
            && owner.PlayerCombatState!.AllCards.Any(card => card is IVarkaHealingListener))
        {
            throw new ForecastUnavailable();
        }
        forecast.Attack(forecast.Count("Hits"));
        forecast.HealOwner(forecast.Count("Heal"));
    }
}
