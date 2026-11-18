namespace VarkaMod.Content.Cards;

/// <summary>乘隙追击：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class OpportunityStrike : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(6m, ValueProp.Move), new CardsVar(1) };

    public OpportunityStrike() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (VarkaTurnHistory.Before(play, CardType.Attack) > 0) await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
