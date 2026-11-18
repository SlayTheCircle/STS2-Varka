namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class AttackDefenseRotationPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner) return;
        if (play.Card.Type == CardType.Skill && VarkaTurnHistory.Before(play, CardType.Skill) == 0)
            await AttackDamageBoostPower.Give(context, Owner.Player!, 4 * Amount, 1, true, play.Card);
        if (play.Card.Type == CardType.Attack && VarkaTurnHistory.Before(play, CardType.Attack) == 0)
            await PowerCmd.Apply<NextSkillGuardPower>(context, Owner, 6 * Amount, Owner, null);
    }
}
