namespace VarkaMod.Content.Cards;

/// <summary>解甲换势：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ArmorShift : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(1) };

    public ArmorShift() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        decimal before = Owner.Creature.Block;
        await BlockCommands.Lose(context, Owner.Creature, 8, Owner.Creature);
        if (Owner.Creature.Block >= before) return;
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        await PlayerCmd.GainEnergy(1, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
