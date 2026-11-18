using VarkaMod.Content.Visuals;
using Godot;
using STS2RitsuLib.Scaffolding.Content;

namespace VarkaMod.Content.RelicPools;

/// <summary>遗物池(TypeList 模式):成员由 [RegisterRelic(typeof(VarkaRelicPool))] 特性聚合。</summary>
public sealed class VarkaRelicPool : TypeListRelicPoolModel
{
    public override string EnergyColorName => VarkaTheme.EnergyColorName;

    public override Color LabOutlineColor => VarkaTheme.Primary;
}
