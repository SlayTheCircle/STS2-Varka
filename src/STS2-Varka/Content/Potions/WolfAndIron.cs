using MegaCrit.Sts2.Core.Entities.Potions;
using VarkaMod.Content.PotionPools;

namespace VarkaMod.Content.Potions;

[RegisterPotion(typeof(VarkaPotionPool))]
public sealed class WolfAndIron : VarkaPotionBase
{
    public override PotionRarity Rarity => PotionRarity.Rare;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override async Task OnUse(PlayerChoiceContext context, Creature? target)
    {

        int exhausted = 0;
        foreach (CardModel card in PileType.Hand.GetPile(Owner).Cards.ToArray())
        {
            if (CombatManager.Instance.IsOverOrEnding) break;
            // 0.107.1 returns Task; 0.111.0 additionally returns the pile result.
            await CardCmd.Exhaust(context, card);
            exhausted++;
        }
        await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, exhausted, Owner.Creature, null);
    }
}
