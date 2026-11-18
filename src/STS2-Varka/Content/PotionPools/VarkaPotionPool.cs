using VarkaMod.Content.Visuals;
using Godot;
using STS2RitsuLib.Scaffolding.Content;

namespace VarkaMod.Content.PotionPools;

/// <summary>药水池(TypeList 模式):成员由 [RegisterPotion(typeof(VarkaPotionPool))] 特性聚合。</summary>
public sealed class VarkaPotionPool : TypeListPotionPoolModel
{
    public override string EnergyColorName => VarkaTheme.EnergyColorName;

    public override Color LabOutlineColor => VarkaTheme.Primary;
}
