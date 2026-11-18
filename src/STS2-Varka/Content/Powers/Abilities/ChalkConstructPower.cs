namespace VarkaMod.Content.Powers;
[RegisterPower]
public sealed class ChalkConstructPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private List<int> _choices = new();
    public void AddChoices(int count) => _choices.Add(count);
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _choices = new List<int>(_choices);
    }
    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Attack || VarkaTurnHistory.Before(play, CardType.Attack) != 0) return;
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
        if (Remembrance.Current(Owner.Player!) == MemoryKind.None)
            foreach (int count in _choices) await Remembrance.ChooseToken(context, Owner.Player!, count);
    }
}
