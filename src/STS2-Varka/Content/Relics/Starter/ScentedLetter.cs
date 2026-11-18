namespace VarkaMod.Content.Relics;

[RegisterRelic(typeof(VarkaRelicPool))]
public sealed class ScentedLetter : LetterRelicBase
{
    protected override IEnumerable<string> RegisteredKeywordIds => new[] { VarkaKeywords.Remembrance };
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override int ChoiceCount => 4;
}
