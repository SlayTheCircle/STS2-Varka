namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class ChillyMemoryPower : RemembrancePower
{
    public override MemoryKind Kind => MemoryKind.Chilly;

    public override async Task ApplyPositiveEffect(PlayerChoiceContext context, Player player, CardModel? source)
        => await Remembrance.ApplyPositiveEffect(context, player, MemoryKind.Chilly, source);

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player == Owner.Player) await ApplyPositiveEffect(context, player, null);
    }
}
