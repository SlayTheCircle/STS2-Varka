namespace VarkaMod.Content.Cards;

/// <summary>顺风蓄锐：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ReserveEnergy : VarkaCardBase
{

    public ReserveEnergy() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ReserveEnergyPower>(context, Owner.Creature, 2, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
