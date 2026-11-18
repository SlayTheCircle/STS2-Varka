namespace VarkaMod.Content.Cards;

/// <summary>四风同归：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
[RegisterDustyTomeCard(typeof(Characters.Varka))]
public sealed class FourWindsConverge : VarkaCardBase
{

    public FourWindsConverge() : base(2, CardType.Power, CardRarity.Ancient, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<FourWindsConvergePower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
