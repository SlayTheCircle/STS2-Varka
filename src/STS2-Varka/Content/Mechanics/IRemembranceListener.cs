namespace VarkaMod.Content.Mechanics;
public interface IRemembranceListener
{
    Task AfterMemoryChanged(PlayerChoiceContext context, Player player, MemoryKind previous, MemoryKind current);
}
