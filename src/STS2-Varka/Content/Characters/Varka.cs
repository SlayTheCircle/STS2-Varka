using VarkaMod.Content.Visuals;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Visuals.StateMachine;
using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Animation;
using STS2RitsuLib.Interop.AutoRegistration;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using VarkaMod.Content.CardPools;
using VarkaMod.Content.Cards;
using VarkaMod.Content.PotionPools;
using VarkaMod.Content.RelicPools;
using VarkaMod.Content.Relics;

namespace VarkaMod.Content.Characters;

/// <summary>
/// 法尔伽角色；自有资产由 VarkaCharacterAssets 注册，战斗姿态使用独立动画状态机。
/// </summary>
[RegisterCharacter]
public sealed class Varka : CharacterModel, IModCreatureCombatAnimationStateMachineFactory
{
    public override Color NameColor => VarkaTheme.Primary;

    public override CharacterGender Gender => CharacterGender.Masculine;

    // 角色门控由世界线第一章的 RequireEpoch 维护。
    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override int StartingHp => 75;

    public override int StartingGold => 99;

    public override CardPoolModel CardPool => ModelDb.CardPool<VarkaCardPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<VarkaRelicPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<VarkaPotionPool>();

    public override IEnumerable<CardModel> StartingDeck => new CardModel[]
    {
        ModelDb.Card<VarkaStrike>(),
        ModelDb.Card<VarkaStrike>(),
        ModelDb.Card<VarkaStrike>(),
        ModelDb.Card<VarkaStrike>(),
        ModelDb.Card<VarkaDefend>(),
        ModelDb.Card<VarkaDefend>(),
        ModelDb.Card<VarkaDefend>(),
        ModelDb.Card<VarkaDefend>(),
        ModelDb.Card<CrossedSlashes>(),
        ModelDb.Card<MarchIntoWind>(),
    };

    public override IReadOnlyList<RelicModel> StartingRelics => new RelicModel[] { ModelDb.Relic<LetterFromSomeone>() };

    public override float AttackAnimDelay => 0.15f;

    public override float CastAnimDelay => 0.4f;

    public override Color EnergyLabelOutlineColor => VarkaTheme.Outline;

    public override Color DialogueColor => VarkaTheme.Ink;

    public override Color MapDrawingColor => VarkaTheme.Ink;

    public override Color RemoteTargetingLineColor => VarkaTheme.Primary;

    public override Color RemoteTargetingLineOutline => VarkaTheme.Outline;

    public override string CharacterSelectSfx => VarkaCharacterAssets.SelectionSfx;

    // 原稿没有音频，转场使用原版通用擦拭反馈。
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

#if !MOD_GAME_0107_1
    // 0.107.1 无此虚属性,其 GenerateAnimator 硬编码的默认映射与本覆写逐项相同,省略即等价。
    protected override List<(AnimState, string)> AnimationStates => new List<(AnimState, string)>
    {
        (new AnimState("attack"), "Attack"),
        (new AnimState("hurt"), "Hit"),
        (new AnimState("cast"), "Cast"),
    };
#endif

    public override List<string> GetArchitectAttackVfx()
    {
        return new List<string> { "vfx/vfx_attack_slash", "vfx/vfx_heavy_blunt", "vfx/vfx_bloody_impact" };
    }

    public ModAnimStateMachine TryCreateCombatAnimationStateMachine(Node visualsRoot)
        => VarkaCombatVisuals.Create(visualsRoot);

}
