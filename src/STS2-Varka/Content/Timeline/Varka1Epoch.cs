using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace VarkaMod.Content.Timeline;

public sealed class Varka1Epoch : CharacterUnlockEpochTemplate<Characters.Varka>
{
    public override string Id => "STS2_VARKA_EPOCH_1";
    public override string StoryId => "Varka";
    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Varka/images/timeline/sts2_varka_epoch_1_thumb.png",
        BigPortraitPath: "res://images/timeline/epoch_portraits/sts2_varka_epoch_1.png");
    protected override IEnumerable<Type> ExpansionEpochTypes => new[] { typeof(Varka2Epoch), typeof(Varka3Epoch), typeof(Varka4Epoch) };
}
