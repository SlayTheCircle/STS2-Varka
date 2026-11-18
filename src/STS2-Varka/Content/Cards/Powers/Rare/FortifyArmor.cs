namespace VarkaMod.Content.Cards;

/// <summary>固阵砺甲：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class FortifyArmor : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<DexterityPower>() };

    public FortifyArmor() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<FortifyArmorPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
