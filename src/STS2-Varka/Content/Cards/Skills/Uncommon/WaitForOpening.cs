namespace VarkaMod.Content.Cards;

/// <summary>静待良机：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class WaitForOpening : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Lose", 10m), new DynamicVar("PerEnergy", 5m) };

    public WaitForOpening() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        decimal loss = Math.Min(Owner.Creature.Block, DynamicVars["Lose"].IntValue);
        await BlockCommands.Lose(context, Owner.Creature, loss, Owner.Creature);
        await PlayerCmd.GainEnergy(Math.Floor(loss / DynamicVars["PerEnergy"].IntValue), Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Lose"].UpgradeValueBy(2m);
        DynamicVars["PerEnergy"].UpgradeValueBy(-1m);
        AddKeyword(CardKeyword.Retain);
    }
}
