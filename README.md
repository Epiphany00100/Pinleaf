# Pinleaf · 桌面随手记

**[Download / 下载 Pinleaf.exe](https://github.com/Epiphany00100/Pinleaf/raw/refs/heads/main/dist/Pinleaf.exe) · [版本说明](https://github.com/Epiphany00100/Pinleaf/releases/latest) · [使用说明](使用说明.txt)**

**Pinleaf** is a lightweight Windows app for sticky notes and pinned screenshots. Keep a figure from a paper in view while you write, compare two charts side by side, or capture a thought without switching away from your work.

Download the standalone executable and double-click it to start. Click **+** to open another note, use the pin to keep it on top, or press **Ctrl + Space** to capture a region. Notes save automatically as local text files. Screenshots stay in memory until you save them as PNGs.

Windows 10/11 x64 · .NET Framework 4.x · Simplified Chinese interface · [MIT License](LICENSE)

打开就能写，点一下图钉就能边看资料边记录。Pinleaf 支持同时置顶多张便签和截图，适合对照论文图表、整理思路和临时记事。

<img src="preview.png" width="350" alt="Pinleaf 薄荷绿便签与两级编号示例">

## 开始使用

1. 点击上方 **Download / 下载 Pinleaf.exe**，将文件保存到电脑。程序可单独运行，中文说明可从上方链接查看。
2. 双击程序，直接输入。点击 **＋** 新建，点击图钉置顶，点击时钟找回历史便签。
3. 点击相机或按 **Ctrl + 空格** 框选截图。拖动贴图可移动，滚轮可缩放。想保留原图，点击贴图上的保存按钮。

适用于 Windows 10 / 11 x64，需系统自带的 .NET Framework 4.x。无需登录。程序未进行数字签名。

## 常用操作

| 操作 | 用法 |
| --- | --- |
| 自动编号 | 行首输入 `1.` 和空格，写好内容后回车 |
| 二级编号 | Tab 进入子项，Shift + Tab 返回主项 |
| 移动条目 | Alt + ↑ / ↓，主项会带着子项一起移动 |
| 缩放和滚动 | 滚轮缩放，Shift + 滚轮浏览长文 |
| 设置 | 切换外观、选择颜色、修改保存目录、查看快捷键 |

如果截图快捷键与输入法冲突，可在 **设置 → 截图** 更换。关闭最后一个窗口后，程序退出。

## 数据在哪里？

文字默认自动保存到桌面的 **随手记 / 文字便签** 文件夹，格式为未加密的 UTF-8 TXT。截图只有手动保存后才会写入 **随手记 / 截图**，格式为 PNG。未保存的贴图关闭后无法恢复。设置和索引保留在当前 Windows 账户的本地应用数据目录，详见使用说明。

## 从源码构建

在装有 .NET Framework 4.x 编译器的 64 位 Windows 上，从仓库根目录打开 PowerShell，运行以下命令。

```powershell
.\src\build.ps1
```

生成的程序位于 `outputs\Pinleaf\Pinleaf.exe`。运行 `src\verify.exe` 可执行界面和存储回归测试。请先关闭正在使用的 Pinleaf，测试会短暂打开窗口，并在当前工作目录生成测试数据。

## License · 许可证

[MIT License](LICENSE) © 2026 Epiphany00100
