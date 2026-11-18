using MegaCrit.Sts2.Core.Entities.Potions;
using VarkaMod.Content.PotionPools;

namespace VarkaMod.Content.Potions;

[RegisterPotion(typeof(VarkaPotionPool))]
public sealed class MarchingCanteen : VarkaPotionBase
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.AnyTime;
    public override TargetType TargetType => TargetType.Self;

    protected override async Task OnUse(PlayerChoiceContext context, Creature? target)
    {
        await CreatureCmd.Heal(Owner.Creature, Owner.Creature.MaxHp * 0.20m);
    }
}
