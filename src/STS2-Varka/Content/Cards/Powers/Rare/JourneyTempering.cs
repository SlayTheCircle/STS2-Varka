namespace VarkaMod.Content.Cards;

/// <summary>远途砺身：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class JourneyTempering : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("MaxHp", 2m) };

    public JourneyTempering() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<JourneyTemperingPower>(context, Owner.Creature, DynamicVars["MaxHp"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["MaxHp"].UpgradeValueBy(1m);
    }
}
