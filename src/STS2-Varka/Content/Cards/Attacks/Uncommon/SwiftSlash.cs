namespace VarkaMod.Content.Cards;

/// <summary>疾步挥斩：按原案与升级表实现。</summary>
[RegisterCard(typeof(VarkaCardPool))]
public sealed class SwiftSlash : VarkaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(12m, ValueProp.Move), new DynamicVar("Energy", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            VarkaKeywords.AddTo(result, VarkaKeywords.Remembrance);
            return result;
        }
    }
    private int _playedTurn = -1;
    public SwiftSlash() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        int turn = Owner.PlayerCombatState!.TurnNumber;
        if (Remembrance.Current(Owner) == MemoryKind.Swift && _playedTurn != turn)
            await PlayerCmd.GainEnergy(DynamicVars["Energy"].IntValue, Owner);
        _playedTurn = turn;
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(3m);
        DynamicVars["Energy"].UpgradeValueBy(1m);
    }
}
