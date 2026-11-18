namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class NextSkillGuardPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Skill) return;
        int block = Amount;
        await PowerCmd.Remove(this);
        await CreatureCmd.GainBlock(Owner, block, ValueProp.Unpowered, null);
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
