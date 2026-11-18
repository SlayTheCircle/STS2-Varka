# STS2-Varka · 法尔伽

[English](README.en.md)

《杀戮尖塔 2》的法尔伽角色模组，正在按完整原案制作。当前实现与限制见 [STATUS.md](STATUS.md)。

游戏支持仅跟随官方稳定版与 Beta 分支各自的最新版，不为旧版本提供 LTS 或持续兼容维护。支持政策见[版本与兼容约定](docs/dev/versioning.md)。

## 当前交付状态

已准备供维护者本地试玩的完整候选包，尚未正式发布到工坊或Release。优先试玩目标为当前 Beta 最新版（实际验收版本见 STATUS），安装步骤见[试玩说明](docs/playtest.md)，实现与验证边界见 [STATUS](STATUS.md)。完整候选包含DLL、PCK及对应清单；单独DLL只用于开发验证。

## 开发

前置:Bash、Python 3.11+、由 `global.json` 选择的 .NET SDK。完整素材构建还需要 Godot 4.5.1 标准版及本地美术。游戏引用来自贡献者自己安装的对应游戏分支;RitsuLib 需要完整的 `compat/`、`shared/` 和 `RitsuLib.References.props`。

```bash
cp .local-dev.env.example .local-dev.env   # 在本机配置中填写依赖和工具位置
./scripts/check.sh                 # 源码检查,不要求游戏 DLL 或美术
./scripts/restore-refs.sh          # 从 GAME_DIR 复制对应分支编译引用
./scripts/build.sh --dll-only      # 只编译 DLL
./scripts/check.sh --full          # 完整素材、编译、PCK 检查
```

详细配置、平台范围和构建步骤见[贡献指南](CONTRIBUTING.md)及[构建管线](docs/dev/pipeline.md)。本地开发工作区存在时,先阅读私有入口 `local_dev/README.md`。

## 文档

- [文档导航](docs/README.md) · [开发规范](docs/dev/README.md) · [设计资料](docs/design/README.md) · [技术历史](docs/history/README.md) · [变更记录](CHANGELOG.md) · [路线图](docs/roadmap.md)
- 社区文件:[行为准则](CODE_OF_CONDUCT.md)、[安全策略](SECURITY.md)、[获取帮助](SUPPORT.md)、[贡献署名](CREDITS.md)。

## 许可与素材

原创软件采用 [MIT](LICENSE),具体范围见[许可说明](LICENSING.md)和[第三方说明](THIRD_PARTY_NOTICES.md)。美术母版由本 Mod 自行提供并确认授权范围，可使用自己的本地目录或私有美术仓,不随源码仓公开,也不使用 Git LFS。

本仓库由 [STS2-Template](https://github.com/SlayTheCircle/STS2-Template) 派生。
