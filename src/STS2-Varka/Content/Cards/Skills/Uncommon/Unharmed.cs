namespace VarkaMod.Content.Cards;

/// <summary>安然无恙：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class Unharmed : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(7m, ValueProp.Move) };
    public override bool GainsBlock => true;

    public Unharmed() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if (Owner.Creature.CurrentHp * 4 >= Owner.Creature.MaxHp * 3) await CardPileCmd.Draw(context, 2, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
    }
}
