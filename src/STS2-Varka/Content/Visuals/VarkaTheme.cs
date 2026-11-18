using Godot;

namespace VarkaMod.Content.Visuals;

internal static class VarkaTheme
{
    public const string EnergyColorName = "varka";
    public const string BigEnergyIconPath = "res://STS2-Varka/images/energy/varka_energy_big.png";
    public const string TextEnergyIconPath = "res://STS2-Varka/images/energy/varka_energy_text.png";
    public static Color Primary => new("41CBC5");
    public static Color Outline => new("1B4855");
    public static Color Ink => new("1F7F8A");
    public static Material FrameMaterial => _frameMaterial ??= ResourceLoader.Load<ShaderMaterial>("res://STS2-Varka/materials/cards/varka_frame.tres");
    private static Material? _frameMaterial;
}
