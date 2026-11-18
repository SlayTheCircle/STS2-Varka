namespace VarkaMod.Content.Cards;

/// <summary>借势回锋：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class ReboundTactics : VarkaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(8m, ValueProp.Move) };

    public ReboundTactics() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (Owner.Creature.HasPower<WeakPower>() || Owner.Creature.HasPower<VulnerablePower>())
        {
            var options = Owner.PlayerCombatState!.DiscardPile.Cards.Where(c => c.Type == CardType.Skill).ToArray();
            if (options.Length == 0) return;
            var selected = await CardSelectCmd.FromSimpleGrid(context, options, Owner, new CardSelectorPrefs(SelectionScreenPrompt, 1));
            await CardPileCmd.Add(selected, PileType.Draw, CardPilePosition.Top);
        }
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(3m);
    }
}
