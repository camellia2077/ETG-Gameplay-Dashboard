# ETG-Gameplay-Dashboard

[中文](README.md) | English

[![License: GPLv3](https://img.shields.io/badge/License-GPLv3-blue.svg)](https://www.gnu.org/licenses/gpl-3.0.html)
[![Platform: Windows](https://img.shields.io/badge/Platform-Windows-0078d4.svg)](#)

`ETG-Gameplay-Dashboard` is a gameplay experience enhancement project for `Enter the Gungeon`, built on `BepInEx`.

This project is licensed under `GPL-3.0-only`; see [LICENSE](LICENSE) for details.

Installation is simple: extract the release package, copy its contents into the game directory, and launch the game. You do not need to install or configure a separate mod platform or launcher. Most features are operated through a graphical interface, with no console commands required. The project combines a richer gameplay experience with practical game modification tools. Key features include:

- **Icon-based browsing and spawning for all items**: Browse game items by category and grant them directly to your character.
- **Information when near items**: View descriptions and related information when approaching items or shop stock in-game.
- **Custom starting items**: Edit starting-item presets and configure fixed items, random pools, and resource grants.
- **Full two-player control support**: Control-panel actions can target Player 1, Player 2, or both, including item grants, health and armor adjustments, and switching each player's character independently.

See the [feature overview](./docs/user-guide/features.md) for more features.

## Installation & Usage

1. We recommend downloading the latest release archive (such as `ETG-Gameplay-Dashboard-vX.Y.Z-ETG.zip`) from [this project's GitHub Releases page](https://github.com/camellia2077/ETG-Gameplay-Dashboard/releases). This makes it easier to verify the package's integrity and helps avoid third-party repackaged versions that may contain ads or have been tampered with.
2. Find the `Enter the Gungeon` installation directory on Windows.
   - It is usually located at: `steam\steamapps\common\Enter the Gungeon`.
   - **Quick way to find it**: In your Steam Library, right-click `Enter the Gungeon` in the left-hand game list, then choose **Manage** -> **Browse local files** to open the game directory.
3. Copy **all files and subfolders inside the extracted folder** (including `BepInEx`, `winhttp.dll`, etc.) into the `Enter the Gungeon` installation directory, allowing files to be overwritten if prompted.
   > Note:
   >
   > **Copy all files and folders inside the extracted folder.**
   >
   > **Copy all files and folders inside the extracted folder.**
   >
   > **Copy all files and folders inside the extracted folder.**
   >
   > (Do not copy the extracted folder itself.)
4. Launch the game, then press `F7` or the default controller shortcut `LB + R3` (hold LB and press the right stick) to open or close the control panel.

### Basic Controls

- Use either the left or right mouse button to click control-panel buttons. Click an input field and type with the keyboard. Use the mouse wheel to scroll through long lists and content.
- On a controller, use the D-pad to move focus on the `Command` and `Settings` pages. Press `A` to confirm and `B` to go back or close the current page. A mouse and keyboard are still recommended for complex lists and text entry.
- The default controller shortcut for opening and closing the panel is `LB + R3`. You can change the shortcut or disable it under `Settings -> Controller`.

For more controls, key-binding options, and feature details, see the [player guide](./docs/user-guide/README.md).

For common usage questions, see the [FAQ](./docs/user-guide/faq.md).

## Development

For development notes, read:

- [src/AGENTS.md](./src/AGENTS.md)

## Data Sources and Attribution

Some item gameplay information in this project comes from the `Enter the Gungeon` community Wiki on `wiki.gg`:

- <https://enterthegungeon.wiki.gg/>

The `Enter the Gungeon` community Wiki's [copyright notice](https://enterthegungeon.wiki.gg/wiki/Enter_the_Gungeon_Wiki%3ACopyrights) states that textual and graphical content it may lawfully license is licensed under `Creative Commons Attribution-NonCommercial-ShareAlike 3.0 Unported (CC BY-NC-SA 3.0)`. The game and related materials remain the property of their respective rights holders. This project has compiled some item gameplay information from the Wiki and presents it in a format suitable for in-game viewing; this notice does not mean that the license covers all Wiki content.

Some Chinese item names in the project were developed with reference to, and in some cases partially adopted from, text results provided by the following repository:

- <https://github.com/Lynx3x/etg-itemtips-cn>

That external repository is publicly marked as licensed under the `MIT License`; this applies only to that repository's content and does not change this project's overall `GPL-3.0-only` license. This project references and incorporates only some of its Chinese text results and does not fully reuse or redistribute all of that repository's content verbatim.

This is an unofficial community project and is not affiliated with `wiki.gg`, `Dodge Roll`, or `Devolver Digital`. Please refer to the source pages and the relevant `wiki.gg` notices for the licensing and site terms that apply to the original content.

## Credits / Open Source Dependencies

Distributed in the player-facing release package:

- [`BepInEx`](https://github.com/BepInEx/BepInEx)
- [`HarmonyX`](https://github.com/BepInEx/HarmonyX)
- [`SpecialAPI/ModTheGungeonAPI`](https://github.com/SpecialAPI/ModTheGungeonAPI) (along with related runtime third-party DLL dependencies)
- Other components bundled through `BepInExPack_EtG`

Implementation references and community inspiration:

- [`SpecialAPI/SaveAPI`](https://github.com/SpecialAPI/SaveAPI)
- [`Nevernamed22/OnceMoreIntoTheBreach`](https://github.com/Nevernamed22/OnceMoreIntoTheBreach)
- [`Glorfindel/ItemTips`](https://gitlab.com/scionofmemory/item-tips)

License and attribution notes:

- Repository-level attribution and dependency notices:
  [THIRD_PARTY_NOTICES.md](./THIRD_PARTY_NOTICES.md)
- Release-package compliance details:
  [docs/operations/release-package.md](./docs/operations/release-package.md)
