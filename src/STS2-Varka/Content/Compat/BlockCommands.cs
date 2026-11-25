namespace VarkaMod.Content.Mechanics;
internal static class BlockCommands
{
    public static Task Lose(PlayerChoiceContext context, Creature target, decimal amount, Creature? remover)
    {
        return CreatureCmd.LoseBlock(context, target, amount, remover);
    }
}
