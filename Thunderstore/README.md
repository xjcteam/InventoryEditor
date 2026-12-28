# InventoryEditor

**In-game item and equipment editor for Risk of Rain 2 · Version 1.0.0**

Edit permanent item stacks and the active equipment slot in a solo run or in a multiplayer session that you host. Press **F8** to open or close the editor. The panel uses Chinese labels; item names and descriptions follow the game language.

## English

### Features

- Adjust permanent item stacks from the current run with quick buttons, the mouse wheel or an exact value.
- Search by localized name, internal name, Simplified Chinese name, full pinyin or pinyin initials. Filter by tier, favourites, recently edited items and sorting mode.
- Replace the active equipment with another available, unconsumed equipment from the current run.
- Save, edit, load, import and export JSON build presets. Choose **Replace**, **Add** or **Top up** when loading.
- As the host, switch between connected players. Each player and backpack has its own one-step undo.
- Configure the toggle key, solo pause, wheel editing, opacity, scale and window position. Risk of Options is optional.

### Requirements and supported sessions

- Risk of Rain 2 and BepInEx 5. The declared dependency is `BepInExPack 5.4.2122`.
- Solo runs, or multiplayer rooms hosted by the local player.
- Joining someone else's room, dedicated servers and multiple local players on one machine are unsupported.
- [Risk of Options](https://thunderstore.io/c/riskofrain2/p/Rune580/Risk_Of_Options/) is optional.

### Installation

When the package is available on Thunderstore, install through Thunderstore or a compatible mod manager and launch the game with mods enabled. The GitHub Release ZIP can be imported locally or installed manually by extracting it to `BepInEx/plugins/InventoryEditor/`. Keep only one `InventoryEditor.dll`; exit the game before upgrading. The plugin ID is `xjcteam.inventoryeditor`.

### Quick start

1. Start a solo run or host a multiplayer room. Press **F8** to open the editor. Solo mode requests a pause by default; use the status shown at the top of the panel. **Multiplayer is never auto-paused.**
2. Select a tier or **All**, turn off **Owned only**, and search for an item such as `Syringe`. Click `+1`, then click Undo to try it.
3. Click a quantity to enter a non-negative integer, or use the row buttons `-10`, `-1`, `+1`, `+10`, `+100` and `-ALL`. Use the Equipment tab to change the active slot.

Pressing F8 again closes the whole panel, including lists and dialogs. Applied edits remain; unsaved preset drafts are lost.

### Editing, clearing and undo

- The displayed count is the permanent stack count for the current run. Item duration, temporary stacks and disk saves are not edited directly. Transformations and other game mechanics still apply.
- **Clear** removes every editable non-hidden item from the selected backpack, including rows hidden by the current filter. Equipment, temporary stacks, hidden items and non-removable items are kept.
- **Undo** restores the permanent stacks and equipment kind from before the last edit, clear, equipment swap or preset load. Each player/backpack keeps one step. Closing and reopening the panel keeps it; changing stage, restarting or replacing the backpack invalidates it.
- Undo is refused if the relevant stacks, equipment or slot changed afterwards. It cannot restore cooldowns, charges or already-triggered effects.

### Host controls and presets

Only the host can use the editor. Each time the panel opens, the local player is selected. Use **Switch player** at the top to choose another connected, active player by name and network ID. All edits, clears and preset operations affect only the selected backpack. Presets, favourites and recent history stay on the host's machine. The panel closes if the target disconnects, the backpack changes, the stage changes, the run restarts or host authority is lost.

The multiplayer host can also add an unconsumed vanilla `ExtraLife` to their own or a teammate's backpack even if it is not in the run's normal availability pool. This exception excludes the used/consumed variants and the larval version, and does not change natural drop rules.

- **Save current backpack** copies the selected player's editable non-hidden permanent items and active equipment into a draft. Editing or saving a draft does not apply it; only **Load** changes the actual backpack.
- **Replace** sets listed counts and removes editable items missing from the preset. **Add** increases existing counts. **Top up** fills only shortages. An equipment-only preset still clears editable items when loaded with Replace; use Add or Top up when you only want to change equipment.
- Presets are JSON files. Stored presets live in `BepInEx/config/InventoryEditor/Presets/`; exchange copies live in `BepInEx/config/InventoryEditor/Exchange/`. Use **Export** to create a shareable JSON file. Extract a shared preset ZIP to JSON before importing. Invalid files and files larger than 1 MiB are skipped and logged.
- A handwritten preset needs `"version": 1`, a non-empty name of at most 40 characters and a required `items` array (write `[]` even for an equipment-only preset) with at most 4096 entries. Each entry needs a non-empty, unique `id` of at most 256 characters and a positive integer `count`; `equipment` is at most 256 characters. At least one item or piece of equipment is required. `"equipment": ""` keeps the current equipment. Item IDs are internal names, for example:

```json
{
  "version": 1,
  "name": "Attack Speed Start",
  "equipment": "",
  "items": [{ "id": "Syringe", "count": 10 }]
}
```

### Configuration

With Risk of Options, edit the main settings in game. Otherwise close the game and edit `BepInEx/config/xjcteam.inventoryeditor.cfg`.

| Setting | Default | Description |
| --- | --- | --- |
| `General.ToggleKey` | `F8` | Open or close the editor; supports single keys and BepInEx key combinations |
| `General.PauseOnOpen` | `true` | Solo only; stop requesting the plugin-initiated pause when disabled |
| `General.WheelEdit` | `true` | Adjust a hovered stack with the wheel; otherwise the wheel scrolls the list |
| `Display.Opacity` | `74` | Background opacity, 25–100% |
| `Display.Scale` | `100` | Window scale, 70–180%; base size 680 × 510, auto-shrunk on small screens |
| `Display.WindowX` / `Display.WindowY` | `5000` / `5000` | Relative position, 0–10000; both 5000 centres the window |
| `Display.LastTier` | `0` | Last selected colour tier; `0` means all |
| `Library.Favorites` / `Library.Recent` | empty | Maintained by the UI; Recent keeps at most 30 item types |

Drag the title bar to move the window. Drag an edge or corner to scale it while keeping its aspect ratio; the position is saved on release.

### Notes

- Automated tests cover preset rules, built-in pinyin data, key-repeat gating and host permission logic, but they cannot replace an in-game check. Different DLC combinations, multiplayer sync and latency, small screens and modded items should be verified in the game.
- Report bugs with the plugin version, game and DLC versions, relevant mods, reproduction steps and matching `BepInEx/LogOutput.log` lines. Remove any personal information before posting.

### Links

- [GitHub repository and full guide](https://github.com/xjcteam/InventoryEditor)
- [Issue tracker](https://github.com/xjcteam/InventoryEditor/issues)
- [Releases](https://github.com/xjcteam/InventoryEditor/releases)

### License

This project is released under the MIT License. The full license text is included as `LICENSE` in the package and repository root.

---

## 中文说明

InventoryEditor 是《雨中冒险 2》的游戏内物品与主动装备编辑器，基于 BepInEx 5。进入单人对局或自己主持的多人房间后，按 `F8` 开关编辑器。界面为中文，物品名称与描述跟随游戏语言。插件只调整本局的永久层数和主动装备，不会直接修改临时层数或磁盘存档。

### 安装与要求

商店上架后，可在 Thunderstore 或 r2modman 等兼容的模组管理器中安装。GitHub Release 的 ZIP 也可通过管理器本地导入，或手动解压到 `BepInEx/plugins/InventoryEditor/`，再以模组模式启动游戏。升级前退出游戏，同一配置中只保留一份 `InventoryEditor.dll`。需要 BepInEx 5（清单依赖 `BepInExPack 5.4.2122`）；Risk of Options 是可选的设置界面。仅支持单人或自己主持的多人房间，不支持加入他人房间、专用服务器和同机多名本地玩家。

### 快速上手

1. 按 `F8` 打开面板，在「物品」页选择分类、搜索或切换「仅已拥有」。搜索支持游戏语言名称、内部名、简体中文名、全拼和拼音首字母，例如 `Syringe`、`zhusheqi`、`zsq`。
2. 用 `-10`、`-1`、`+1`、`+10`、`+100`、滚轮或点击数量输入精确值；`-ALL` 或 `0` 移除该物品的永久层数。在「装备」页更换当前主动装备。
3. 单人模式默认请求暂停，以面板顶部状态为准；联机不会自动暂停。再次按 `F8` 会关闭整个面板和弹窗，已应用的修改保留，未保存的预设草稿丢失。
4. 每位玩家、每个背包保留一步撤销，可恢复上一次改量、清空、换装或加载预设前的状态。换关、重开、更换背包或相关层数随后被改动后，可能无法撤销；冷却、充能和已触发的效果不会恢复。清空会移除筛选结果以外的所有可编辑非隐藏物品，操作前请核对目标。

### 联机房主与预设

- 只有本地玩家是房主时可用。每次打开默认选中自己；点击「切换玩家」可按昵称和网络编号选择已连接且仍在参战的队友。改量、换装、清空和加载只作用于当前选中的背包。目标断线、背包或关卡变化、重开对局或失去房主权限时，面板自动关闭。
- 联机房主还可为自己或队友添加未消耗的原版 `ExtraLife`（迪奥最好的朋友），即使它不在本局可用清单中。该例外不包括过世版本或多能性幼体，也不会改变自然掉落规则。
- 「保存当前背包」只创建草稿；「加载」才会应用。覆盖会清除预设未列出的可编辑物品，叠加会追加数量，补足只补齐不足。只想换装备时请选择补足或叠加，因为仅含装备的预设使用覆盖也会清空可编辑物品。
- 预设保存在 `BepInEx/config/InventoryEditor/Presets/`；导入和导出的副本位于 `Exchange/`。分享的预设 ZIP 需先解压为 JSON。手写预设的 `version` 必须为 `1`，名称非空且不超过 40 个字符；`items` 是必需数组（仅装备的预设也须写 `[]`），最多 4096 项，每项 `id` 非空、不超过 256 个字符且不重复，`count` 为正整数；`equipment` 不超过 256 个字符。每份至少包含一种物品或一件装备，超过 1 MiB 或格式错误的文件会被跳过并写入日志。

### 配置与限制

安装 Risk of Options 后可在游戏内调整快捷键（默认 `F8`）、单人自动暂停（默认开启）、滚轮改量（默认开启）、背景不透明度（默认 `74`）和窗口缩放（默认 `100`）。未安装时退出游戏并编辑 `BepInEx/config/xjcteam.inventoryeditor.cfg`。拖动标题栏可移动窗口，拖动边缘或角落可等比缩放。

自动化测试覆盖预设规则、内置拼音数据、快捷键去抖和房主权限等逻辑，但不能替代实机验证；不同 DLC、多人同步、窗口缩放和模组物品仍应在游戏内确认。问题反馈请附上插件版本、游戏和 DLC 版本、相关模组、复现步骤及 `BepInEx/LogOutput.log` 相关片段，并先移除个人信息或令牌。

[GitHub 仓库与完整指南](https://github.com/xjcteam/InventoryEditor) · [问题反馈](https://github.com/xjcteam/InventoryEditor/issues) · [版本发布](https://github.com/xjcteam/InventoryEditor/releases)

### 许可证

本项目采用 MIT License，完整许可见仓库根目录的 `LICENSE` 文件。
