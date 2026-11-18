using MegaCrit.Sts2.Core.Entities.Potions;
using VarkaMod.Content.PotionPools;

namespace VarkaMod.Content.Potions;

[RegisterPotion(typeof(VarkaPotionPool))]
public sealed class MondstadtVintage : VarkaPotionBase
{
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;
    protected override IEnumerable<string> RegisteredKeywordIds => new[] { VarkaKeywords.Remembrance };
    protected override async Task OnUse(PlayerChoiceContext context, Creature? target)
    {
        await Remembrance.ChooseToken(context, Owner, 4);
    }
}
