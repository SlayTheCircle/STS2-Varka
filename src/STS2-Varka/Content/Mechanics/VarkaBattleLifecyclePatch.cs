using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;

namespace VarkaMod.Content.Mechanics;

[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCombatStart))]
internal static class VarkaBattleLifecyclePatch
{
    private static void Postfix(IRunState runState, ICombatState? combatState, ref Task __result)
        => __result = Initialize(__result, runState, combatState);
    private static async Task Initialize(Task original, IRunState run, ICombatState? combat)
    {
        await original;
        if (combat is null) return;
        // Other characters can obtain Varka cards; their healing history also matters.
        foreach (Player player in run.Players)
            if (!player.Creature.HasPower<VarkaBattleRecordPower>())
                await PowerCmd.Apply<VarkaBattleRecordPower>(new ThrowingPlayerChoiceContext(), player.Creature, 1, player.Creature, null);
    }
}
