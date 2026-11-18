using VarkaMod.Content.Visuals;
using Godot;
using STS2RitsuLib.Scaffolding.Content;

namespace VarkaMod.Content.CardPools;

/// <summary>
/// 卡池(TypeList 模式):池成员由各卡类上的 [RegisterCard(typeof(VarkaCardPool))] 特性自动聚合,
/// 本类只负责主题属性。增删卡 = 增删卡类文件,无需改动本文件。
/// 自有能量图与卡框主题由 VarkaTheme 提供。
/// 卡框着色:vanilla 全部卡框共用一张底图,颜色即 HSV 着色参数(h, s, v)。
/// </summary>
public sealed class VarkaCardPool : TypeListCardPoolModel
{
    public override string Title => "varka";

    public override string EnergyColorName => VarkaTheme.EnergyColorName;

    public override Material? PoolFrameMaterial => VarkaTheme.FrameMaterial;

    public override string? BigEnergyIconPath => VarkaTheme.BigEnergyIconPath;
    public override string? TextEnergyIconPath => VarkaTheme.TextEnergyIconPath;

    public override Color DeckEntryCardColor => VarkaTheme.Primary;

    public override Color EnergyOutlineColor => VarkaTheme.Outline;

    public override bool IsColorless => false;
}
