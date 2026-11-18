using STS2RitsuLib.Scaffolding.Content;

namespace VarkaMod.Content.Powers;

/// <summary>Native Temporary families require explicit overrides for both icon sizes.</summary>
internal static class VarkaTemporaryPowerAssets
{
    public static PowerAssetProfile For(PowerModel power)
    {
        string path = $"res://{ModEntry.ModId}/images/powers/{power.GetType().Name}.png";
        string? available = Godot.ResourceLoader.Exists(path) ? path : null;
        return new PowerAssetProfile(IconPath: available, BigIconPath: available);
    }
}
