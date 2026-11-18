namespace VarkaMod.Content.Cards;

/// <summary>攻防轮转：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class AttackDefenseRotation : VarkaCardBase
{

    public AttackDefenseRotation() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<AttackDefenseRotationPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
