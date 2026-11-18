using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace VarkaMod.Content.Timeline;

public sealed class Varka3Epoch : RelicUnlockEpochTemplate
{
    public override string Id => "STS2_VARKA_EPOCH_3";
    public override string StoryId => "Varka";
    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Varka/images/timeline/sts2_varka_epoch_3_thumb.png",
        BigPortraitPath: "res://images/timeline/epoch_portraits/sts2_varka_epoch_3.png");
    protected override IEnumerable<Type> RelicTypes => new[] { typeof(Relics.KnightsMailbox), typeof(Relics.SoulOfBoreas), typeof(Relics.FavoniusInsignia) };
}
