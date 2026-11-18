using System.Reflection;
using HarmonyLib;
using STS2RitsuLib.Interop;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Timeline;
using STS2RitsuLib.Timeline;
using STS2RitsuLib.Unlocks;

namespace VarkaMod.Content.Timeline;

internal sealed class VarkaTimeline : IModTypeDiscoveryContributor
{
    public void Contribute(Harmony harmony, IReadOnlyDictionary<string, Assembly> assemblies, Type modType)
    {
        // Compound model IDs exist only after the built-in attribute registration pass.
        if (modType == typeof(VarkaTimeline)) Register();
    }

    private static void Register()
    {
        var timeline = ModTimelineRegistry.For(ModEntry.ModId);
        timeline.RegisterStory<VarkaStory>();
        timeline.RegisterStoryEpoch<VarkaStory, Varka1Epoch>();
        timeline.RegisterStoryEpoch<VarkaStory, Varka2Epoch>();
        timeline.RegisterStoryEpoch<VarkaStory, Varka3Epoch>();
        timeline.RegisterStoryEpoch<VarkaStory, Varka4Epoch>();
        ModTimelineLayoutRegistry.RegisterAutoTimelineSlotBeforeEraColumn(typeof(Varka1Epoch), EpochEra.FarFuture0, ModEntry.ModId);
        ModTimelineLayoutRegistry.RegisterAutoTimelineSlotInEpochColumn(typeof(Varka2Epoch), typeof(Varka1Epoch), ModEntry.ModId);
        ModTimelineLayoutRegistry.RegisterAutoTimelineSlotInEpochColumn(typeof(Varka3Epoch), typeof(Varka1Epoch), ModEntry.ModId);
        ModTimelineLayoutRegistry.RegisterAutoTimelineSlotInEpochColumn(typeof(Varka4Epoch), typeof(Varka1Epoch), ModEntry.ModId);

        var unlocks = ModUnlockRegistry.For(ModEntry.ModId);
        unlocks.RequireEpoch<Characters.Varka, Varka1Epoch>();
        // The design names the unlock but does not specify a trigger. Use an already available character.
        unlocks.UnlockCharacterAfterRunAs(typeof(Ironclad), typeof(Varka1Epoch));
        foreach (var type in new Varka2Epoch().EnumerateUnlockCardTypes())
            unlocks.RequireEpoch(type, typeof(Varka2Epoch));
        foreach (var type in new Varka3Epoch().EnumerateUnlockRelicTypes())
            unlocks.RequireEpoch(type, typeof(Varka3Epoch));
        foreach (var type in Varka4Epoch.UnlockTypes)
            unlocks.RequireEpoch(type, typeof(Varka4Epoch));
        unlocks.UnlockEpochAfterWinAs<Characters.Varka, Varka2Epoch>();
        unlocks.UnlockEpochAfterBossVictories<Characters.Varka, Varka3Epoch>(3);
        unlocks.UnlockEpochAfterAscensionOneWin<Characters.Varka, Varka4Epoch>();
    }
}
