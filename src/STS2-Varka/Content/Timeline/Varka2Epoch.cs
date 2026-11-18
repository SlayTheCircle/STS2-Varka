using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace VarkaMod.Content.Timeline;

public sealed class Varka2Epoch : CardUnlockEpochTemplate
{
    public override string Id => "STS2_VARKA_EPOCH_2";
    public override string StoryId => "Varka";
    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Varka/images/timeline/sts2_varka_epoch_2_thumb.png",
        BigPortraitPath: "res://images/timeline/epoch_portraits/sts2_varka_epoch_2.png");
    protected override IEnumerable<Type> CardTypes => new[] { typeof(Cards.ExpeditionEcho), typeof(Cards.FollowTheWind), typeof(Cards.IAmTheNorthwind) };
}
