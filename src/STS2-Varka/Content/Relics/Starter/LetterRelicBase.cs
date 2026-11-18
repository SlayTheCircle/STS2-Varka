namespace VarkaMod.Content.Relics;

/// <summary>信笺共同的思念选项与每 9 点实际支付能量触发；计数仅在当前战斗保留。</summary>
public abstract class LetterRelicBase : VarkaRelicBase
{
    private int _energySpent;
    private int _triggerCount;
    protected abstract int ChoiceCount { get; }

    public override Task BeforeCombatStart()
    {
        _energySpent = 0;
        _triggerCount = 0;
        return Task.CompletedTask;
    }

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext context, ICombatState combatState)
    {
        if (player == Owner && Owner.PlayerCombatState!.TurnNumber == 1)
            await Remembrance.ChooseToken(context, Owner, ChoiceCount);
    }

    public override async Task AfterEnergySpent(CardModel card, int amount)
    {
        if (card.Owner != Owner || amount <= 0) return;
        _energySpent += amount;
        int triggers = _energySpent / 9 - _triggerCount;
        if (triggers <= 0) return;
        _triggerCount += triggers;
        Flash();
        await VarkaChoiceDispatch.Run(this, Owner, async context =>
        {
            for (int i = 0; i < triggers; i++)
                await Remembrance.ChooseToken(context, Owner, ChoiceCount);
        });
    }
}
