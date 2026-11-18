using HarmonyLib;

namespace VarkaMod.Content.Mechanics;

/// <summary>Native Heal reports requested HP in AfterCurrentHpChanged, even at full HP.
/// Capture the real gain before HealInternal; full-health attempts must not trigger cards.</summary>
[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Heal))]
internal static class VarkaHealingPatch
{
    private static void Prefix(Creature creature, decimal amount, out int __state)
        => __state = Math.Max(0, (int)Math.Min(creature.CurrentHp + amount, creature.MaxHp) - creature.CurrentHp);
    private static void Postfix(Creature creature, int __state, ref Task __result)
        => __result = Complete(__result, creature, __state);
    private static async Task Complete(Task original, Creature creature, int amount)
    {
        await original;
        await VarkaHealing.Notify(creature, amount);
    }
}
