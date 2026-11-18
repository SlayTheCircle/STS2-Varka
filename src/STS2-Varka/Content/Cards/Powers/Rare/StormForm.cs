namespace VarkaMod.Content.Cards;

/// <summary>狂飙形态：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class StormForm : VarkaCardBase
{

    public StormForm() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<StormFormPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
