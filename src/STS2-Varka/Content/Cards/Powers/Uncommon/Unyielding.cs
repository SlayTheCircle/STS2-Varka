namespace VarkaMod.Content.Cards;

/// <summary>百折不屈：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class Unyielding : VarkaCardBase
{

    public Unyielding() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<UnyieldingPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}
