using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models.Events;

namespace VarkaMod.Content.Timeline;

/// <summary>Keep Varka's intentionally unwritten Architect dialogue compatible with native victory.</summary>
[HarmonyPatch(typeof(TheArchitect), "LoadDialogue")]
internal static class VarkaArchitectFallbackPatch
{
    private static readonly FieldInfo DialogueLines = AccessTools.Field(typeof(AncientDialogue), "<Lines>k__BackingField")
        ?? throw new MissingFieldException(typeof(AncientDialogue).FullName, "<Lines>k__BackingField");

    private static void Postfix(TheArchitect __instance, ref AncientDialogue? ____dialogue)
    {
        if (__instance.Owner?.Character is not Characters.Varka || ____dialogue is not null) return;

        // Both supported games permit zero lines in this UI path, but WinRun still reads
        // EndAttackers. The constructor requires a line; an actual empty collection keeps
        // the native Proceed option without inventing text or leaving an empty speech UI.
        var fallback = (AncientDialogue)RuntimeHelpers.GetUninitializedObject(typeof(AncientDialogue));
        DialogueLines.SetValue(fallback, Array.Empty<AncientDialogueLine>());
        ____dialogue = fallback;
    }
}
