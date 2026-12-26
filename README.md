# ETG-Gameplay-Dashboard

中文 | [English](README_en.md)

[![License: GPLv3](https://img.shields.io/badge/License-GPLv3-blue.svg)](https://www.gnu.org/licenses/gpl-3.0.html)
[![Platform: Windows](https://img.shields.io/badge/Platform-Windows-0078d4.svg)](#)

`ETG-Gameplay-Dashboard` 是一个基于 `BepInEx` 的《挺进地牢》（Enter the Gungeon）游戏体验优化项目。

本项目整体采用 `GPL-3.0-only` 许可证，详见 [LICENSE](LICENSE)。

安装简单：解压发布包，将其中的文件复制到游戏目录，再启动游戏即可；无需另外安装或配置 Mod 平台、启动器。主要功能都通过图形界面操作，不需要输入控制台命令。项目将丰富的游玩体验改善与实用的游戏修改功能结合起来，重点特色包括：

- **带图标的全物品浏览与生成**：按类别浏览游戏物品，并直接发放到角色。
- **靠近物品查看信息**：在游戏中接近物品或商店商品时查看相关说明与信息。
- **自定义开局物品**：编辑开局物品预设，配置固定物品、随机池与资源发放。
- **完整双人操作支持**：控制面板操作可指定玩家 1、玩家 2 或双方，包括道具发放、生命值与护甲调整，以及分别切换两位玩家的角色。

更多功能见[功能介绍](./docs/user-guide/features.md)。

## 安装与使用

1. 建议优先从[本项目 GitHub 仓库的 Releases 页面](https://github.com/camellia2077/ETG-Gameplay-Dashboard/releases)下载最新版本的发布压缩包（如 `ETG-Gameplay-Dashboard-vX.Y.Z-ETG.zip`），这样更方便校验完整性，也能避免第三方打包版本被加广告或篡改。
2. 找到 Windows 上《挺进地牢》（Enter the Gungeon）的游戏安装目录。
   - 通常位于：`steam\steamapps\common\Enter the Gungeon`。
   - **快速查找方法**：在 Steam 库中，右键点击左侧列表的《挺进地牢》游戏，选择 **管理** -> **浏览本地文件** 即可直接打开游戏目录。
3. 将解压出来的文件夹**内部的所有文件与子文件夹**（包括 `BepInEx`、`winhttp.dll` 等）复制并覆盖粘贴到 `Enter the Gungeon` 游戏安装目录下。
   > 注意：
   >
   > **复制解压后文件夹内部的所有文件(包括文件夹)**
   >
   > **复制解压后文件夹内部的所有文件(包括文件夹)**
   >
   > **复制解压后文件夹内部的所有文件(包括文件夹)**
   >
   > （不要复制解压后的单个文件夹）。
4. 启动游戏后，按 `F7` 或手柄默认组合键 `LB + R3`（按住 LB 并按下右摇杆）打开或关闭控制面板。

### 基本操作

- 鼠标左键或右键都可以点击控制面板按钮；点击输入框后用键盘输入，滚轮可滚动长列表和内容。
- 手柄方向键可在 `Command` 和 `Settings` 页面移动焦点；按 `A` 确认，按 `B` 返回或关闭当前页面。复杂列表和文本输入仍建议使用鼠标与键盘。
- 手柄默认用 `LB + R3` 开关面板；可以在 `Settings -> Controller` 更换组合键或关闭手柄快捷键。

更多操作、按键配置和功能说明请查看[玩家使用指南](./docs/user-guide/README.md)。

常见问题请查看[使用常见问题](./docs/user-guide/faq.md)。

## 开发

有关开发说明请阅读：

- [src/AGENTS.md](./src/AGENTS.md)

## 数据来源与署名

项目中的部分物品游玩信息数据来自 `wiki.gg` 上的《挺进地牢》社区 Wiki：

- <https://enterthegungeon.wiki.gg/>

《挺进地牢》社区 Wiki 的[版权说明](https://enterthegungeon.wiki.gg/wiki/Enter_the_Gungeon_Wiki%3ACopyrights)明确指出：Wiki 上其有权许可的文字与图形内容采用 `Creative Commons Attribution-NonCommercial-ShareAlike 3.0 Unported (CC BY-NC-SA 3.0)` 许可。游戏及相关素材仍归其各自权利人所有。本项目从该 Wiki 整理部分物品游玩信息，并以适合游戏内查看的方式展示；此说明不表示 Wiki 上所有内容均由该许可覆盖。

项目中的部分中文物品名称在开发过程中参考并部分直接采用了下列仓库提供的文本结果：

- <https://github.com/Lynx3x/etg-itemtips-cn>

该外部仓库公开标注为 `MIT License`；这仅适用于该仓库的内容，不改变本项目整体采用的 `GPL-3.0-only` 许可证。本项目仅参考并吸收了其中的部分中文文本结果，并未完整复用或原样分发该仓库全部内容。

本项目为非官方社区项目，与 `wiki.gg`、`Dodge Roll` 或 `Devolver Digital` 无隶属关系。原始内容的许可与站点条款请以来源页面及 `wiki.gg` 的相关说明为准。

## 致谢 / 开源依赖

分发在面向玩家的发布包中：

- [`BepInEx`](https://github.com/BepInEx/BepInEx)
- [`HarmonyX`](https://github.com/BepInEx/HarmonyX)
- [`SpecialAPI/ModTheGungeonAPI`](https://github.com/SpecialAPI/ModTheGungeonAPI) (以及相关的运行期第三方 DLL 依赖)
- 其他通过 `BepInExPack_EtG` 捆绑分发的组件

实现参考与社区灵感来源：

- [`SpecialAPI/SaveAPI`](https://github.com/SpecialAPI/SaveAPI)
- [`Nevernamed22/OnceMoreIntoTheBreach`](https://github.com/Nevernamed22/OnceMoreIntoTheBreach)
- [`Glorfindel/ItemTips`](https://gitlab.com/scionofmemory/item-tips)

许可证与署名说明：

- 仓库级署名和依赖声明：
  [THIRD_PARTY_NOTICES.md](./THIRD_PARTY_NOTICES.md)
- 发布包合规性细节：
  [docs/operations/release-package.md](./docs/operations/release-package.md)
