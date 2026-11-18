namespace VarkaMod.Content.Cards;

/// <summary>破围夺势：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class BreakOut : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(13m, ValueProp.Move) };

    public BreakOut() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        bool attacking = play.Target!.Monster?.IntendsToAttack == true;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (attacking) await PlayerCmd.GainEnergy(1, Owner);
        else await CardPileCmd.Draw(context, 2, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(4m);
    }
}
