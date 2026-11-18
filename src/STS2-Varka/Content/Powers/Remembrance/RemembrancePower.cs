namespace VarkaMod.Content.Powers;

public abstract class RemembrancePower : VarkaPowerBase
{
    public abstract MemoryKind Kind { get; }
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    /// <summary>当前思念的正面效果；供思念自身钩子复用，不代表一次思念切换。</summary>
    public abstract Task ApplyPositiveEffect(PlayerChoiceContext context, Player player, CardModel? source);
}
