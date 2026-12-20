namespace VarkaMod.Content.Relics;

[RegisterRelic(typeof(VarkaRelicPool))]
public sealed class SoulOfBoreas : VarkaRelicBase
{
    private int _pendingIntangible;
    public override RelicRarity Rarity => RelicRarity.Rare;
    public override bool ShowCounter => PendingIntangible > 0;
    public override int DisplayAmount => PendingIntangible;

    [MegaCrit.Sts2.Core.Saves.Runs.SavedProperty]
    public int PendingIntangible
    {
        get => _pendingIntangible;
        set
        {
            AssertMutable();
            _pendingIntangible = value;
            InvokeDisplayAmountChanged();
        }
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromPower<IntangiblePower>() };
#if MOD_GAME_0115_0
    public override decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? source, DamagePreviewTiming timing)
#else
    public override decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? source)
#endif
        => target == Owner.Creature && amount > 0 && amount >= target.CurrentHp ? 0 : amount;
    public override async Task AfterModifyingHpLostAfterOsty()
    {
        Flash();
        // The finished combat room keeps its CombatState until the player leaves it.
        if (!CombatManager.Instance.IsInProgress || Owner.Creature.CombatState is null)
        {
            PendingIntangible += 2;
            return;
        }
        await PowerCmd.Apply<IntangiblePower>(new ThrowingPlayerChoiceContext(), Owner.Creature, 2, Owner.Creature, null);
    }

    public override async Task BeforeCombatStart()
    {
        int pending = PendingIntangible;
        if (pending <= 0) return;
        PendingIntangible = 0;
        Flash();
        await PowerCmd.Apply<IntangiblePower>(new ThrowingPlayerChoiceContext(), Owner.Creature, pending, Owner.Creature, null);
    }
}
