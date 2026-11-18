namespace VarkaMod.Content.Cards;

/// <summary>归风凯歌：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ReturnBreeze : VarkaCardBase
{
    public ReturnBreeze() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<EnergyNextTurnPower>(context, Owner.Creature, 2, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
