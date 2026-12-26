# 常见问题

## 按 F7 打不开控制面板怎么办？

可以按下面的顺序检查：

1. **确认键盘的 F7 键能正常工作。** 可以在浏览器中搜索“键盘测试”，打开键盘测试页面后按 F7 检查按键是否有响应。
2. **尝试按 `Fn + F7`。** 部分笔记本或键盘会把 F7 的默认功能分配给其他操作，需要同时按住 `Fn` 才能发送标准的 F7 按键。
3. 如果键盘快捷键仍无法使用，可以尝试使用手柄默认组合键：按住 `LB` 并按下右摇杆（`R3`）。也可以在游戏中通过其他可用方式打开面板后，在 `Settings -> Keyboard` 检查或更改键盘快捷键，并在 `Settings -> Controller` 检查手柄快捷键设置。
4. 部分游戏安全检测程序可能会拦截本项目的内存注入，导致控制面板无法打开。《挺进地牢》没有提供 Lua 等脚本扩展接口，因此本项目通过内存注入实现游戏内功能。遇到这种情况，可以退出正在运行的游戏安全检测程序，再重新启动游戏。

## 4K 屏幕上如何调整控制面板大小？

在控制面板右上角打开设置，进入 `Settings -> Display`，可以切换控制面板大小。该尺寸切换功能适用于 1080p 和 2K 屏幕；目前程序暂不支持在 4K 屏幕上切换控制面板大小。

## 如何在 Steam Deck 上使用本项目？

需要在 SteamOS 桌面模式下将游戏切换为 Windows 版本，并通过 Proton 运行。

1. 按下 Steam Deck 电源键，选择 **切换至桌面模式**（Switch to Desktop），然后打开 Steam 客户端。
2. 在 Steam 库中右键 `Enter the Gungeon`，选择 **属性**（Properties）-> **兼容性**（Compatibility），勾选 **强制使用特定的 Steam Play 兼容性工具**（Force the use of a specific Steam Play compatibility tool），并选择一个较新的 Proton 版本，例如 Proton 9.0 或 Proton Experimental。Steam 会下载所需文件，并通过 Proton 运行 Windows 版本的游戏。
3. 将独立版（standalone）压缩包中的所有文件和文件夹解压到游戏根目录，也就是包含 `EtG.exe` 的文件夹。
4. 在游戏属性的 **通用**（General）页面，将以下内容填入 **启动选项**（Launch Options）：

   ```text
   WINEDLLOVERRIDES="winhttp=n,b" %command%
   ```

   如果该设置无效，可以尝试：

   ```text
   WINEDLLOVERRIDES="winhttp.dll=n,b" %command%
   ```

5. 关闭属性窗口并从 Steam 启动游戏。BepInEx 加载成功后，按 `F7` 打开或关闭控制面板。如果面板没有打开，请按上面的步骤排查 F7 快捷键。
