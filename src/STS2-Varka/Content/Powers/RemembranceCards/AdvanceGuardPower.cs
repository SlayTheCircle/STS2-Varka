namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class AdvanceGuardPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private List<(int Block, int Attacks)> _blocks = new();
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _blocks = new List<(int Block, int Attacks)>(_blocks);
    }
    public static async Task Give(PlayerChoiceContext context, Player player, int block, CardModel source)
    {
        var power = await PowerCmd.Apply<AdvanceGuardPower>(context, player.Creature, block, player.Creature, source);
        if (power is null) return;
        power._blocks.Add((block, 2));
    }
    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Attack || _blocks.Count == 0) return;
        int block = _blocks.Sum(b => b.Block);
        _blocks = _blocks.Where(b => b.Attacks > 1).Select(b => (b.Block, b.Attacks - 1)).ToList();
        await CreatureCmd.GainBlock(Owner, block, ValueProp.Unpowered, null);
        if (_blocks.Count == 0) await PowerCmd.Remove(this);
        else if (Amount != _blocks.Sum(b => b.Block))
            await PowerCmd.ModifyAmount(context, this, _blocks.Sum(b => b.Block) - Amount, Owner, null);
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
