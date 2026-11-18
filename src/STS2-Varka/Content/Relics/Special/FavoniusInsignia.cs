namespace VarkaMod.Content.Relics;

[RegisterRelic(typeof(VarkaRelicPool))]
public sealed class FavoniusInsignia : VarkaRelicBase
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromPower<ArtifactPower>() };
    public override async Task BeforeCombatStart()
        => await PowerCmd.Apply<ArtifactPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, 1, Owner.Creature, null);
}
