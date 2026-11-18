namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class CalmRetreatPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        var hand = Owner.Player!.PlayerCombatState!.Hand.Cards;
        if (!hand.Any(c => c.Type == CardType.Attack) || !hand.Any(c => c.Type == CardType.Skill)) return;
        foreach (var type in new[] { CardType.Attack, CardType.Skill })
        {
            var selected = await CardSelectCmd.FromHand(context, Owner.Player,
                new CardSelectorPrefs(new LocString("card_selection", "STS2_VARKA_RETAIN_PAIR"), 0, Amount), c => c.Type == type, this);
            foreach (var card in selected) card.GiveSingleTurnRetain();
        }
    }
}
