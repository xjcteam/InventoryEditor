# InventoryEditor

<img align="right" width="112" height="112" src="Thunderstore/icon.png" alt="InventoryEditor 图标">

[![最新版本](https://img.shields.io/github/v/release/xjcteam/InventoryEditor?display_name=tag&sort=semver&style=flat-square)](https://github.com/xjcteam/InventoryEditor/releases/latest)
[![BepInEx 5](https://img.shields.io/badge/BepInEx-5.x-5b6eae?style=flat-square)](https://github.com/BepInEx/BepInEx)
[![.NET Standard 2.1](https://img.shields.io/badge/.NET-netstandard%202.1-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/standard/net-standard)

InventoryEditor 是《雨中冒险 2》（Risk of Rain 2）的游戏内物品与主动装备编辑器，基于 **BepInEx 5**。进入单人对局或自己主持的多人对局后，按 `F8` 即可调整背包的永久物品层数、替换主动装备，以及保存、加载和分享预设。

插件界面为中文，物品名称与描述跟随游戏语言。它只调整本局内存中的永久层数与主动装备，不会直接修改临时层数或磁盘存档。

**当前版本：v1.0.0** · [下载](https://github.com/xjcteam/InventoryEditor/releases/latest) · [问题反馈](https://github.com/xjcteam/InventoryEditor/issues)

## 目录

- [功能特性](#功能特性)
- [环境要求](#环境要求)
- [安装](#安装)
- [快速上手](#快速上手)
- [使用指南](#使用指南)
  - [界面与查找](#界面与查找)
  - [调整永久层数](#调整永久层数)
  - [清空与撤销](#清空与撤销)
  - [房主联机](#房主联机)
  - [背包预设](#背包预设)
- [配置](#配置)
- [常见问题](#常见问题)
- [构建与开发](#构建与开发)
  - [项目结构](#项目结构)
  - [本地构建与测试](#本地构建与测试)
  - [PowerShell 脚本](#powershell-脚本)
  - [已知限制](#已知限制)
- [贡献与反馈](#贡献与反馈)
- [许可证](#许可证)

## 功能特性

- **编辑永久层数**：用 `-10`、`-1`、`+1`、`+10`、`+100`、滚轮、快捷按钮或精确输入调整数量，并可一键清空或移除单种物品。
- **查找与整理**：按游戏名称、内部名、简体中文名、全拼或拼音首字母搜索；按品质筛选，使用收藏、最近记录和多种排序。
- **更换主动装备**：在当前槽位中选择本局可用且未消耗的装备。
- **房主联机**：自己主持多人房间时，可为已连接的队友调整背包，每位玩家各有独立的一步撤销。
- **背包预设**：保存、编辑、导入、导出预设，支持覆盖、叠加和补足三种加载模式；源码附带 8 套基础游戏示例。
- **安全操作**：清空和加载前确认目标，修改前在内存中备份，并在背包发生后续变化时拒绝不安全的撤销。
- **可配置界面**：调整快捷键、自动暂停、滚轮改量、不透明度、缩放和窗口位置；支持 Risk of Options 与配置文件。

## 环境要求

| 组件 | 要求 | 说明 |
| --- | --- | --- |
| 游戏 | 《雨中冒险 2》 | 支持单人或自己主持的多人对局 |
| 模组加载器 | BepInEx 5 | 清单依赖 `BepInExPack 5.4.2122` |
| 设置界面 | Risk of Options | 可选，用于游戏内调整主要设置 |
| 游戏模式 | 单人或本地玩家为房主 | 不支持加入他人房间、专用服务器和同机多名本地玩家 |
| 构建工具链 | .NET 10 SDK | 仅从源码构建、测试或打包时需要 |

## 安装

本项目的正式发布包位于 [GitHub Releases](https://github.com/xjcteam/InventoryEditor/releases)。下载 `InventoryEditor.zip` 后，可通过模组管理器本地导入，或按下文手动安装。商店发布渠道如尚未开放，不影响 GitHub 发布包的使用。

### 使用模组管理器

如果 r2modman 等管理器支持本地导入 Thunderstore 格式的 ZIP，可将下载的 `InventoryEditor.zip` 导入当前配置，再以模组模式启动游戏。管理器不提供本地导入时，请使用手动安装。`Risk of Options` 是可选依赖。

### 手动安装

1. 确认已安装 BepInEx 5，并且游戏能以模组模式启动。
2. 从 [GitHub Releases](https://github.com/xjcteam/InventoryEditor/releases) 下载 `InventoryEditor.zip`；也可以使用本地构建的 `bin/InventoryEditor.zip`。
3. 将压缩包解压到 `BepInEx/plugins/InventoryEditor/`，也可以只把 `InventoryEditor.dll` 放入现有插件目录。
4. 启动游戏并进入单人对局或自己主持的房间，按 `F8` 打开面板。

插件 ID 为 `xjcteam.inventoryeditor`。同一配置中只应安装一份 `InventoryEditor.dll`；升级前请退出游戏。

## 快速上手

1. 进入单人对局，或自己主持多人房间。加入他人的房间、专用服务器和同机多名本地玩家不受支持。
2. 按 `F8` 打开或关闭面板。单人模式默认请求暂停，请以面板顶部的“已暂停”或“游戏进行中”状态为准；**联机时游戏不会暂停**。
3. 在「物品」页选择「全部」，关闭「仅已拥有」，搜索 `zsq`。找到士兵的注射器后点 `+1`，再点「撤销」即可试用。

再次按 `F8` 会关闭整个面板，包括列表和弹窗。已经应用的修改会保留，未保存的预设草稿会丢失。

## 使用指南

### 界面与查找

| 页签 | 内容 |
| --- | --- |
| 物品 | 本局可添加或目标背包已持有的非隐藏物品 |
| 收藏 | 点击行首星标收藏的物品 |
| 最近 | 最近通过行内按钮、滚轮或指定数量改过层的物品，最新在前，最多保留 30 种 |
| 装备 | 可将当前主动装备替换为其他本局可用装备 |
| 预设 | 新建、保存、编辑、加载、导入和导出预设 |

- **搜索**：支持游戏当前语言的名称、内部名、简体中文名、完整拼音和拼音首字母。例如 `Syringe`、`zhusheqi`、`zsq`。
- **分类**：可按全部、白色、绿色、红色、黄色、月球、虚空和其他筛选；「仅已拥有」只显示永久层数大于 0 的物品。分类、搜索和「仅已拥有」可组合使用；收藏与最近是两个独立页签，同样支持这些筛选条件。
- **排序**：点击「排序」在颜色、名称升序和数量降序之间切换；「最近」页始终按编辑时间倒序显示。
- **查看效果**：将鼠标停在图标或名称上，可查看游戏内置的物品描述。

### 调整永久层数

面板中的数量是物品在本局内没有到期时间的**永久层数**。插件只调整永久层数与主动装备，不会直接修改临时层数或磁盘存档；物品转化等游戏机制仍会生效。

| 想做什么 | 操作 |
| --- | --- |
| 小幅增减 | 使用 `-10`、`-1`、`+1`、`+10`、`+100`；将鼠标停在数量上滚动滚轮可每次增减一层 |
| 指定数量 | 点击持有数量，输入非负整数，按回车或点「应用」 |
| 移除一种物品 | 点 `-ALL`，或将数量设为 `0` |
| 更换主动装备 | 打开「装备」页，搜索并点击「装备」替换当前槽位 |

「装备」页只列出本局可掉落、未消耗且可用的装备。换装和改量共用同一套撤销机制，详见下文“清空与撤销”；换装只能替换当前生效的装备槽，不会改动其他槽位。

### 清空与撤销

**清空**会确认后移除目标背包中所有可移除的非隐藏永久物品，**包括当前筛选结果以外的物品**。装备、临时层数、隐藏物品和不可移除物品会保留。

**撤销**可恢复上一次改量、清空、换装或加载预设前的永久层数和装备种类：

- 每位玩家、每个背包只保留一步撤销。关闭再打开面板仍可撤销；换关、重开对局或更换背包后失效。
- 如果相关层数、装备或槽位在此后被改动，插件会拒绝撤销，避免覆盖新的变化。
- 撤销不能恢复冷却、充能或已经触发的效果。

### 房主联机

只有自己主持的房间才能使用编辑器。每次打开面板时默认选中自己；点击顶部的「切换玩家」，可按昵称和网络编号选择本局已连接且仍在参战的玩家。新队友加入后，重新打开列表即可刷新。

- 改量、换装、清空和预设操作都只针对**当前选中的背包**。清空或加载前请核对目标玩家。
- 每位玩家各有一步撤销；预设文件、收藏和最近记录都保存在房主本地。
- 目标断线、背包被替换、进入新关卡、重开对局或失去房主权限时，面板会自动关闭。
- 加入他人的房间、专用服务器以及同机多名本地玩家均不受支持；插件只服务于唯一的本地房主。
- 联机房主还可为自己或队友添加未消耗的原版 `ExtraLife`（迪奥最好的朋友），即使它不在本局可用清单中。此例外不包含过世版本或多能性幼体，也不会改变正常掉落规则。

### 背包预设

#### 新建、保存与编辑

- 「新建」创建空草稿；「保存当前背包」复制目标玩家当前可移除的非隐藏永久物品和正在生效的主动装备。
- 在草稿中可修改名称、搜索并增删物品层数，以及选择「使用当前装备」或「不更换装备」。物品留空或填 `0` 会从草稿中移除。
- 保存和编辑草稿不会改变实际背包，只有「加载」才会应用。删除预设文件后无法用背包的「撤销」恢复。

#### 选择加载模式

点击「加载模式」循环切换，再点「加载」核对并确认。假设现在有 5 个注射器、3 根撬棍，预设只写了 10 个注射器：

| 模式 | 规则 | 加载后的注射器 | 加载后的撬棍 |
| --- | --- | ---: | ---: |
| 覆盖（默认） | 设为预设数量，并清除未列出的可编辑物品 | 10 | 0 |
| 叠加 | 在已有数量上追加 | 15 | 3 |
| 补足 | 只补齐不足的数量，已有更多时保留 | 10 | 3 |

**只想换装备时，请选「补足」或「叠加」。** 仅含装备的预设使用「覆盖」也会清空可编辑物品。三种模式都会应用预设指定的主动装备；预设选择「不更换装备」时则保留当前装备。

加载前会检查物品和装备在当前对局中是否可用，并在内存中备份相关状态。遇到缺失物品或装备时，先编辑预设移除对应条目。成功加载后，可一次撤销这次物品和装备变更。

#### 导入、导出与分享

首次打开「预设」页后，会在当前 BepInEx 配置目录（`Paths.ConfigPath`；r2modman 配置中即该配置的 `BepInEx/config/`）下创建两个文件夹：

| 目录 | 用途 |
| --- | --- |
| `BepInEx/config/InventoryEditor/Presets/` | 已保存的预设。可直接放入 JSON，再在预设主页点「刷新」 |
| `BepInEx/config/InventoryEditor/Exchange/` | 导入和导出的副本。放入 JSON 后点「导入 JSON」→「预览并导入」→「保存」 |

点击「导出」会在 `Exchange` 中生成独立的 JSON 文件。收到别人分享的预设 ZIP 时，请先解压为 JSON。源码目录的 `Presets/BaseGame/` 另有 8 套基础游戏搭配示例，未随插件 ZIP 打包。

手写 JSON 时使用物品内部名，`version` 必须为 `1`，名称非空且不超过 40 个字符；`items` 是必需数组（仅装备的预设也须写 `[]`），最多 4096 项，每项的 `id` 非空且不超过 256 个字符、`count` 为正整数，同一 `id` 只能出现一次；`equipment` 不超过 256 个字符。每份预设至少包含一种物品或一件装备，`"equipment": ""` 表示不更换当前装备。下例会保留当前装备：

```json
{
  "version": 1,
  "name": "攻速起步",
  "equipment": "",
  "items": [{ "id": "Syringe", "count": 10 }]
}
```

插件会跳过格式错误或超过 1 MiB 的文件，并将详情写入日志。

## 配置

安装 **Risk of Options** 后，可在游戏的模组设置中调整快捷键、自动暂停、滚轮改量、不透明度和缩放。也可以在 r2modman 的配置编辑器中修改，或退出游戏后编辑 `BepInEx/config/xjcteam.inventoryeditor.cfg`。

| 分区 | 配置项 | 默认值 | 说明 |
| --- | --- | --- | --- |
| General | `ToggleKey` | `F8` | 打开或关闭编辑器，支持单键和 BepInEx 组合键 |
| General | `PauseOnOpen` | `true` | 仅单人模式生效；关闭后不再请求插件发起的暂停 |
| General | `WheelEdit` | `true` | 鼠标停在数量上时滚轮改量；关闭后滚轮只滚动列表 |
| Display | `Opacity` | `74` | 背景不透明度，范围 25～100% |
| Display | `Scale` | `100` | 窗口缩放，范围 70～180%；原始尺寸 680 × 510，小屏自动缩小 |
| Display | `WindowX`、`WindowY` | `5000` | 相对位置，范围 0～10000；两项均为 5000 时居中 |
| Display | `LastTier` | `0` | 上次选择的颜色分类，`0` 表示全部 |
| Library | `Favorites`、`Recent` | 空 | 收藏与最近记录，由界面自动维护 |

拖动标题栏左侧可移动窗口，拖动边缘或角落可等比缩放窗口，松开后自动保存位置。

## 常见问题

**按 F8 没有反应？**  
确认已通过模组模式进入单人对局或自己主持的房间，并检查 `ToggleKey`。再到当前配置的 `BepInEx/LogOutput.log` 搜索 `InventoryEditor`，确认加载的版本；同时确保没有同时存在两份插件 DLL。

**搜不到物品？**  
回到「物品」页，选择「全部」，关闭「仅已拥有」并清空搜索框。列表通常只包含本局可用或已持有的非隐藏物品。拼音未命中时可改用游戏名称或内部名；多音字、第三方物品和未启用的 DLC 都可能影响结果。

**房主找不到迪奥最好的朋友？**  
选择「红色」或「全部」，搜索 `ExtraLife`。联机房主可添加未消耗的原版 `ExtraLife`（迪奥最好的朋友），即使它不在本局可用清单中；该例外不包含过世版本或多能性幼体，也不会改变自然掉落规则。

**导入后没有看到预设？**  
确认文件位于当前配置的正确目录，并且是已解压的单个 JSON。检查是否完成了「预览并导入」和「保存」，名称是否与已有预设重复，以及物品数量是否有效。格式错误或超过 1 MiB 的文件会被跳过，详情见日志。

## 构建与开发

### 项目结构

```text
.
├── .github/workflows/       # 标签触发的构建、GitHub Release 与 Thunderstore 发布工作流
├── Presets/BaseGame/        # 8 套基础游戏预设示例（不随 ZIP 发布）
├── src/InventoryEditor/      # 插件源码（netstandard2.1）
│   ├── Core/                # 预设规则、房主权限、撤销与状态逻辑
│   ├── Services/            # 搜索与拼音支持
│   ├── UI/                  # 面板、列表、窗口和预设界面
│   └── Resources/           # 内置拼音数据
├── tests/InventoryEditor.Tests/ # xUnit 单元测试（net10.0）
├── Thunderstore/            # 双语商店说明、图标与 tcli 配置
├── build.ps1                # 本地构建、测试与部署脚本
├── Directory.Build.props    # 构建属性和本机配置入口
├── LICENSE                  # MIT License
├── manifest.json            # Thunderstore 包清单
└── InventoryEditor.sln       # 解决方案
```

### 本地构建与测试

需要 .NET 10 SDK。编译、测试和打包不依赖已安装的游戏、BepInEx 或 r2modman。包源映射见 `NuGet.config`，依赖版本由 `packages.lock.json` 锁定。

```powershell
dotnet restore InventoryEditor.sln --locked-mode
dotnet build InventoryEditor.sln -c Release --no-restore
dotnet test InventoryEditor.sln -c Release --no-build
```

首次还原依赖需要联网；升级依赖后运行 `dotnet restore --force-evaluate`，并检查两份 `packages.lock.json` 的变更。MSBuild 会把 `InventoryEditor.dll` 和 `InventoryEditor.zip` 输出到 `bin/`，Debug 与 Release 共用该目录。ZIP 包含插件 DLL、`manifest.json`、`icon.png`、双语商店说明 `Thunderstore/README.md` 和 `LICENSE`。

默认编入 Risk of Options 集成，运行时仅在插件存在时启用；使用 `-NoOptions` 可构建不含该集成的调试版本。

### PowerShell 脚本

```powershell
# 构建 Release、打包并运行测试
.\build.ps1 -Test

# 构建不含 Risk of Options 集成的调试版本
.\build.ps1 -Configuration Debug -NoOptions

# 关闭游戏后，测试通过再部署到指定配置
.\build.ps1 -Test -Deploy -Profile 'D:\Profiles\Default'
```

只有 `-Deploy` 会写入 r2modman。默认部署到 Default 配置；`-Profile` 指向包含 `BepInEx` 的目录。也可将 `Directory.Build.local.props.example` 复制为 `Directory.Build.local.props` 并填写 `Profile`。

部署脚本会原位替换唯一的 `InventoryEditor.dll`；未安装时创建 `BepInEx/plugins/InventoryEditor/`，发现多份同名 DLL 时停止。

### 自动化测试范围

自动化测试覆盖预设加载模式与校验、内置拼音数据、快捷键去抖、房主权限及原版 `ExtraLife` 例外等纯逻辑。跨关切换、不同 DLC 组合、多人同步、窗口渲染和模组设置菜单仍需在游戏内验证。

## 已知限制

- 不支持加入他人的房间、专用服务器和同机多名本地玩家；仅单人或唯一的本地房主可使用。
- 只编辑当前对局中的永久物品层数与当前主动装备，不改写磁盘存档，也不直接修改临时层数。物品转化、消耗和触发效果仍由游戏处理。
- 撤销每位玩家、每个背包仅保留一步；换关、重开、更换背包或相关状态被后续修改后可能无法恢复。撤销不能恢复冷却、充能或已经触发的效果。
- 清空会移除目标背包中筛选范围以外的可编辑物品；仅含装备的预设使用「覆盖」也会清空可编辑物品，操作前请核对目标与加载模式。
- 上述自动化测试不能替代实机验收；不同关卡、DLC、多人延迟、窗口缩放和模组组合仍需在游戏内确认。

## 贡献与反馈

欢迎通过 [GitHub Issues](https://github.com/xjcteam/InventoryEditor/issues) 报告问题或提出建议。提交问题时请附上插件版本、游戏与 DLC 版本、已安装的相关模组、复现步骤及 `BepInEx/LogOutput.log` 中的相关片段；请先移除个人信息或令牌。

提交 Pull Request 前，请说明变更目的、对玩家可见的行为变化和验证方式，并运行构建与测试。涉及游戏内行为的改动，请注明实机验证的玩法环境、关卡和模组组合。

## 许可证

本项目采用 [MIT License](LICENSE) 开源。

Copyright (c) 2026 xjcteam
