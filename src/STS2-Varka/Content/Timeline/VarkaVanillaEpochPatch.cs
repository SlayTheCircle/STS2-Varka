using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Saves.Managers;

namespace VarkaMod.Content.Timeline;

/// <summary>Varka has registered story conditions rather than vanilla per-act epoch IDs.</summary>
[HarmonyPatch(typeof(ProgressSaveManager), "ObtainCharUnlockEpoch")]
internal static class VarkaVanillaEpochPatch
{
    private static bool Prefix(Player localPlayer) => localPlayer.Character is not Characters.Varka;
}
