namespace VarkaMod.Content.Relics;

[RegisterRelic(typeof(VarkaRelicPool))]
[RegisterTouchOfOrobasRefinement(typeof(ScentedLetter))]
public sealed class LetterFromSomeone : LetterRelicBase
{
    protected override IEnumerable<string> RegisteredKeywordIds => new[] { VarkaKeywords.Remembrance };
    public override RelicRarity Rarity => RelicRarity.Starter;
    protected override int ChoiceCount => 2;
}
