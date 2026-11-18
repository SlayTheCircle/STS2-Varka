namespace VarkaMod.Content.Cards;

/// <summary>乘风逐胜：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class RideWindToVictory : VarkaCardBase
{

    public RideWindToVictory() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<RideWindToVictoryPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
