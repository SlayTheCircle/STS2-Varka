namespace VarkaMod.Content.Cards;

/// <summary>生机续行：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class RenewedJourney : VarkaCardBase
{

    public RenewedJourney() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<RenewedJourneyPower>(context, Owner.Creature, 2, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
