using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Content.Patches;
namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class AdverseWindStrengthPower : TemporaryStrengthPower, IModPowerAssetOverrides
{
    public PowerAssetProfile AssetProfile => VarkaTemporaryPowerAssets.For(this);
    public string? CustomIconPath => AssetProfile.IconPath;
    public string? CustomBigIconPath => AssetProfile.BigIconPath;
    public override AbstractModel OriginModel => ModelDb.Card<RaiseAgainstWind>();
}
