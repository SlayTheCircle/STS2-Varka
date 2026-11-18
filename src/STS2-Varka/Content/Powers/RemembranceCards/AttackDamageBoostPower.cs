namespace VarkaMod.Content.Powers;

[RegisterPower]
public sealed class AttackDamageBoostPower : VarkaPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private sealed class Grant
    {
        public int Damage;
        public int Attacks;
        public int? ExpiresTurn;
    }
    private List<Grant> _grants = new();
    private Dictionary<CardModel, Stack<int>> _active = new();
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _grants = _grants.Select(g => new Grant { Damage = g.Damage, Attacks = g.Attacks, ExpiresTurn = g.ExpiresTurn }).ToList();
        _active = _active.ToDictionary(kv => kv.Key, kv => new Stack<int>(kv.Value.Reverse()));
    }
    public static async Task Give(PlayerChoiceContext context, Player player, int damage, int attacks, bool thisTurn, CardModel source)
    {
        var power = player.Creature.GetPower<AttackDamageBoostPower>()
            ?? await PowerCmd.Apply<AttackDamageBoostPower>(context, player.Creature, 1, player.Creature, source);
        if (power is null) return;
        power._grants.Add(new Grant { Damage = damage, Attacks = attacks,
            ExpiresTurn = thisTurn ? player.PlayerCombatState!.TurnNumber : null });
        await power.Refresh(context);
    }
    private int PendingDamage => _grants.Where(g => g.Attacks > 0).Sum(g => g.Damage);
    protected override decimal ModifyDamageAdditiveCore(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? card)
    {
        if (dealer != Owner || card?.Type != CardType.Attack || !props.IsPoweredAttack()) return 0;
        return _active.TryGetValue(card, out var stack) && stack.Count > 0 ? stack.Peek() : PendingDamage;
    }
    public override Task BeforeCardPlayed(CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Attack) return Task.CompletedTask;
        if (!_active.TryGetValue(play.Card, out var stack)) _active[play.Card] = stack = new();
        stack.Push(PendingDamage);
        foreach (var grant in _grants.Where(g => g.Attacks > 0)) grant.Attacks--;
        return Task.CompletedTask;
    }
    public override async Task AfterCardPlayedLate(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card.Type != CardType.Attack) return;
        if (_active.TryGetValue(play.Card, out var stack) && stack.Count > 0) stack.Pop();
        await Refresh(context);
    }
    private async Task Refresh(PlayerChoiceContext context)
    {
        _grants.RemoveAll(g => g.Attacks <= 0);
        if (_grants.Count == 0 && _active.Values.All(s => s.Count == 0)) { await PowerCmd.Remove(this); return; }
        int display = Math.Max(1, PendingDamage);
        if (Amount != display) await PowerCmd.ModifyAmount(context, this, display - Amount, Owner, null);
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        int turn = Owner.Player!.PlayerCombatState!.TurnNumber;
        _grants.RemoveAll(g => g.ExpiresTurn <= turn);
        await Refresh(context);
    }
}
