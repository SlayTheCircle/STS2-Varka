# 美术贡献需求

法尔伽原稿只交付文字，美术采用新制母版；外观依据[官方角色展示](https://genshin.hoyoverse.com/en/news/detail/162722)，保持金发蓝眼、黑甲青蓝外衣、白毛领、白裤与双大剑。当前完成范围和缺件统一见 [STATUS](../../STATUS.md)。

四种思念以同一蜡封书信为主体，分别配火焰、水流、雷光与冰晶。角色姿态保持同一服装与双剑身份，正常、攻击、技能、倒下、休息、商店分图制作；选人、头像、四手势、四章纪元、能量和主题分别接线。卡图逐张按实际效果制作，完成范围由STATUS维护。原生Temporary派生状态同时声明小图与大图路径，并登记强制资源槽；同机制母版可明确复用。

## 通用规格

| 资源类别 | 规格约定 | 输出路径（相对 assets/&lt;ModId&gt;/） |
|---|---|---|
| 常规卡图 | 25:19 横图窗（参考 750×570） | `images/cards/<ClassName>.png` |
| 先古卡图 | 竖图窗（参考 606×852）；不要把常规比例套到先古卡上 | `images/cards/<ClassName>.png` |
| 遗物 | 256×256 透明底主图 + `_outline` 描边 + 大图 | `images/relics/` |
| 药水 | 256² 主图 + 描边 | `images/potions/` |
| 能力图标 | 256×256 透明底 | `images/powers/<ClassName>.png` |
| 附魔徽记 | 256²；同族效果可共用一枚徽记、以文本区分 | `images/enchantments/` |
| 能量计 | 透明主图；big 与 text 两枚 | `images/energy/` |
| 角色立绘／头像／手势 | 按 CharacterAssetProfile 各槽位规格 | `images/characters/`、`images/hands/` |
| 纪元肖像 | 全局域大图 + 272×174 缩略图 | `assets/global/images/timeline/epoch_portraits/` |

## 管线约定

- 母版不入公开仓；组织内使用组织私有美术仓（`STS2-<Mod>-art`），外部维护者可以使用自己的私有目录或美术仓，均经 `ART_SOURCE_DIR` 接入。完整相对路径（含扩展名）绑定类名，目录与文件名不要求一致；派生步骤见[素材手册](../dev/assets.md)。
- Base 家族按类名约定解析路径、缺图回退占位；新增资源槽时同步更新 `audit-assets.py` 的检查面与派生脚本映射。
- 工坊封面为独立预览图，不进游戏资源包； Steam 推荐 JPG／PNG。上传图保留标题文字并检查小尺寸辨识度。
- 修改输入映射时同步更新派生脚本和资源使用方。完整素材与 PCK 检查不能代替游戏内验收。
