namespace VarkaMod.Content.Cards;

/// <summary>逆境整军：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class RallyInAdversity : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(5m, ValueProp.Move) };
    public override bool GainsBlock => true;

    public RallyInAdversity() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CardPileCmd.Draw(context, Owner.Creature.CurrentHp * 2 < Owner.Creature.MaxHp ? 2 : 1, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(3m);
    }
}
