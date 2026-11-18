using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace VarkaMod.Content.Timeline;

public sealed class Varka4Epoch : PotionUnlockEpochTemplate
{
    public override string Id => "STS2_VARKA_EPOCH_4";
    public override string StoryId => "Varka";
    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Varka/images/timeline/sts2_varka_epoch_4_thumb.png",
        BigPortraitPath: "res://images/timeline/epoch_portraits/sts2_varka_epoch_4.png");
    internal static readonly IReadOnlyList<Type> UnlockTypes = Array.AsReadOnly(new[] { typeof(Potions.MondstadtVintage), typeof(Potions.WolfAndIron), typeof(Potions.MarchingCanteen) });
    protected override IEnumerable<Type> PotionTypes => UnlockTypes;
}
