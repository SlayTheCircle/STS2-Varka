namespace VarkaMod.Content.Cards;

/// <summary>霜骑来援：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class FrostKnightAid : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(7m, ValueProp.Move), new BlockVar(4m, ValueProp.Move) };
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromCard<ChillyMemory>() };
    public FrostKnightAid() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        bool chilly = Remembrance.Current(Owner) == MemoryKind.Chilly;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if (chilly) await CreatureCmd.GainBlock(Owner.Creature, 4, ValueProp.Move, play);
        else await CardPileCmd.AddGeneratedCardToCombat(CombatState!.CreateCard<ChillyMemory>(Owner), PileType.Hand, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Block"].UpgradeValueBy(1m);
    }
}
