namespace VarkaMod.Content.Mechanics;

public interface IVarkaHealingListener
{
    Task AfterVarkaHealing(PlayerChoiceContext context, Player player, int amount, bool firstThisTurn);
}
