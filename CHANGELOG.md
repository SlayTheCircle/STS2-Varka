# 变更记录

## [Unreleased]

## [0.1.1] - 2026-12-20

### 兼容 / Compatibility

- 适配游戏 Beta 0.115.0（保留 Stable 0.111.1），两版均需 RitsuLib 0.6.24 或更高版本；Beta 0.115.0 沿用 RitsuLib 0.114.0 ABI 基线。
- 更新北风残魂 `ModifyHpLostAfterOstyLate` 签名以匹配 0.115.0，并将 Beta 可选 Random Foreseer 适配升级到 0.20.x 接口。
- Adapt for Slay the Spire 2 Beta 0.115.0 (keeping Stable 0.111.1); both targets require RitsuLib 0.6.24 or newer, with Beta 0.115.0 reusing the RitsuLib 0.114.0 ABI baseline.
- Update Soul of Boreas' `ModifyHpLostAfterOstyLate` signature for 0.115.0 and update the optional Beta Random Foreseer adapter to the 0.20.x contract.

### 工坊摘要 / Workshop summary

适配游戏 Beta 0.115.0（保留正式版 0.111.1），依赖升级至 RitsuLib 0.6.24+，并同步更新 Beta 端 Random Foreseer 0.20.x 可选预测适配。

Adapted for game Beta 0.115.0 (keeping Stable 0.111.1), updated the minimum dependency to RitsuLib 0.6.24+, and updated optional Beta Random Foreseer support for 0.20.x.

## [0.1.0] - 2026-12-01

### 法尔伽 / Varka

法尔伽每在战斗中消耗 9 点能量，就能用信笺再选一次「谁人的思念」。初始信笺二选一，精炼后四选一。首发包含 91 张主卡、4 张生成牌、5 件遗物和 3 种药水。

Every 9 Energy Varka spends in combat, his letter offers another Remembrance. Choose from two options with the starter letter or four with the refined letter. Includes 91 main cards, four generated cards, five relics and three potions.

### 兼容 / Compatibility

- 正式版 0.111.1 与 Beta 0.114.0 均需 RitsuLib 0.6.16 或更高版本。
- Both targets require RitsuLib 0.6.16 or newer. Optional Random Foreseer support was tested with 0.13.21 on stable and 0.17.1 on beta.

## [Pre-release history]

### Balance

- 按 Mirror 的反馈调整清泉涤尘、挺剑立誓、归风凯歌、破釜前行、重整旗鼓（原余力成盾）、百折不屈、生机续行、润锋连斩和远途砺身。润锋连斩的 Random Foreseer 预测同步结算治疗。
- Apply Mirror's balance feedback to Cleansing Spring, Sword Oath, Return Breeze, Desperate Advance, Rally the Ranks (formerly Excess into Shield), Unyielding, Renewed Journey, Flowing Blade, and Journey Tempering. Include Flowing Blade's healing in Random Foreseer forecasts.

### Compatibility

- 将活跃游戏目标调整为 0.107.1／0.113.1，RitsuLib 0.113.x 兼容目标保持 0.113.0，最低依赖为 0.6.12，并更新变体打包与构建配置。
- Target game versions 0.107.1 / 0.113.1, retain RitsuLib compatibility target 0.113.0 for the 0.113.x series, require RitsuLib 0.6.12 or newer, and update variant packaging and build configuration.


- 根据第二轮试玩反馈调整乘隙追击、从容整备、润锋连斩、归风凯歌、极速行军、解甲换势、静风澄思、北风决胜、白垩构筑和听凭风引；最新费用、升级和候选规则以现行卡表为准。
- 听凭风引改为每回合首次退出思念后选择其他思念的一次正面效果，不再随机进入思念；白垩构筑的基础／升级混合叠层分别保留各自候选数。
- 根据试玩反馈绑定思念的负面效果：退出炽热／迅疾时移除对应易伤／虚弱，保留其他来源；重复炽热力量也全部清理。
- 修正初始及精炼信笺：每场战斗每消耗9点能量，再次分别从2张／4张谁人的思念中选择1张加入手牌，不再直接重复当前思念的正面效果。
- 调整交错斩击、迎风进军、烈战不息、轻装疾斩、踏阵前行、烈风赴战、侦骑报讯、霜骑来援与狼伴疾行；包含基础／升级数值、0费、去消耗和分支变化。
- 按完整原案建立法尔伽角色工程、完整花名册和升级参考。
- 实现全部91张主卡及升级、4张生成牌、角色机制、5件遗物和3种药水。
- 补齐思念联动、回血记录、攻击次数监听、永久成长及联机专属卡的效果代码。
- 接入双语本地化、已交付素材映射、双游戏分支编译与隔离运行验证。
- 补齐剩余74张独立卡图，全部95张卡图接入素材派生，并通过完整素材与0.111.0 DLL／PCK检查。
- 北风残魂现在也能阻止事件致命伤害；战斗外获得的无实体累计保存，在下场战斗开始时发放，遗物计数显示待发层数。
- 修复法尔伽没有建筑师原稿对白时原生通关收尾访问空对话的问题，保留无台词的继续按钮。
- 首领胜利结算跳过法尔伽不存在的原版拼接章节ID，继续按已注册的独立章节条件推进。
- 准备0.111.0优先的完整本地试玩候选，附0.107.1编译目标；完整局存读档、卡牌及原生界面验证范围见状态页。
- 未完成项与验证边界由 [STATUS](STATUS.md) 维护，尚未形成发行版本。
