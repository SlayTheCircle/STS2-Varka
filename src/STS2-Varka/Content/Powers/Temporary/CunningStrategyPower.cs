using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Content.Patches;
namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class CunningStrategyPower : TemporaryStrengthPower, IModPowerAssetOverrides
{
    public PowerAssetProfile AssetProfile => VarkaTemporaryPowerAssets.For(this);
    public string? CustomIconPath => AssetProfile.IconPath;
    public string? CustomBigIconPath => AssetProfile.BigIconPath;
    public override AbstractModel OriginModel => ModelDb.Card<CunningStrategy>();
    protected override bool IsPositive => false;
}
