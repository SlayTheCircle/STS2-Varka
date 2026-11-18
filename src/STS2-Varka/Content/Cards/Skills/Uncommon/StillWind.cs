namespace VarkaMod.Content.Cards;

/// <summary>静风澄思：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class StillWind : VarkaCardBase
{
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }

    public StillWind() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        bool exited = await Remembrance.Enter(context, Owner, MemoryKind.None, this);
        if (exited) await CardPileCmd.Draw(context, 2, Owner);
        if (exited) await PlayerCmd.GainEnergy(1, Owner);
    }
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
