namespace VarkaMod.Content.Cards;

/// <summary>烈战不息：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class RelentlessBattle : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Strength", 1m), new DynamicVar("GreaterStrength", 2m) };

    public RelentlessBattle() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var power = await PowerCmd.Apply<RelentlessBattlePower>(context, Owner.Creature, DynamicVars["Strength"].IntValue, Owner.Creature, this);
        if (power is not null) power.VulnerableBonus++;
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
