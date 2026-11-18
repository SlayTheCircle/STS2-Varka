namespace VarkaMod.Content.Cards;

/// <summary>风起前夜：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class EveOfTheWind : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("PerX", 5m), new CalculationBaseVar(0m), new CalculationExtraVar(5m),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) => card.Pile?.Type == PileType.Play
            ? card.ResolveEnergyXValue() : MegaCrit.Sts2.Core.Hooks.Hook.ModifyXValue(card.CombatState!, card, card.Owner.PlayerCombatState?.Energy ?? 0)) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            return result;
        }
    }
    public override bool GainsBlock => true;
    protected override bool HasEnergyCostX => true;
    public EveOfTheWind() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        int x = ResolveEnergyXValue();
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(Owner.Creature), ValueProp.Move, play);
        if (x > 0) await PowerCmd.Apply<EnergyNextTurnPower>(context, Owner.Creature, x, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["PerX"].UpgradeValueBy(2m);
        DynamicVars.CalculationExtra.UpgradeValueBy(2m); AddKeyword(CardKeyword.Retain);
    }
}
