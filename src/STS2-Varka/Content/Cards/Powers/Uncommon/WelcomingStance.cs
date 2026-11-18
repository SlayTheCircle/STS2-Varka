namespace VarkaMod.Content.Cards;

/// <summary>迎敌架势：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class WelcomingStance : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<WeakPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Weak", 1m) };

    public WelcomingStance() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<WelcomingStancePower>(context, Owner.Creature, DynamicVars["Weak"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Weak"].UpgradeValueBy(1m);
    }
}
