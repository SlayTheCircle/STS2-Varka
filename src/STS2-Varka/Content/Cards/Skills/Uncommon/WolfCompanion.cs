namespace VarkaMod.Content.Cards;

/// <summary>狼伴疾行：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class WolfCompanion : VarkaCardBase
{
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public WolfCompanion() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        if (await Remembrance.Enter(context, Owner, MemoryKind.Swift, this)) await PlayerCmd.GainEnergy(2, Owner);
        else await CardPileCmd.Draw(context, 2, Owner);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        AddKeyword(CardKeyword.Retain);
    }
}
