# 构建说明（Build）

本文说明如何从源码构建老爹系列游戏启动器、如何自备游戏载荷与 Ruffle，
以及如何用 NSIS 打包安装程序。

> **先说清边界：本仓库只有启动器代码。**
> 游戏本体（SWF）、游戏图标原图、Ruffle 二进制都不在仓库内，
> `.gitignore` 已排除 `Payload/`、`PayloadEn/`、`*.swf`、`ruffle.exe`、
> `bin/`、`obj/`、`*.exe` 等。构建出的启动器在没有载荷时能打开，
> 但点击游戏会提示载荷缺失——载荷须由构建者/使用者自备（见下）。

## 前置条件

| 工具 | 用途 | 说明 |
|---|---|---|
| .NET 10 SDK | 构建启动器（WPF） | https://dotnet.microsoft.com/download/dotnet |
| Windows 10/11（x64） | 运行与实机验证 | WPF 只能在 Windows 上运行；毛玻璃、快捷方式、卸载、Ruffle 启动都需实机确认 |
| NSIS 3.x | 打包安装程序 | https://nsis.sourceforge.io/ ；Linux 上可用发行版的 `nsis` 包交叉构建 |
| Ruffle（自备） | 运行 Flash 版游戏 | 见「自备 Ruffle」 |
| 游戏载荷（自备） | 游戏本体 SWF | 见「自备游戏载荷」 |

在 Linux 上可以完成编译与 NSIS 打包，但无法运行验证 WPF 界面；
交付前请在 Windows 10 与 Windows 11 各实机检查一遍
（毛玻璃表现、向导语言、快捷方式、卸载、游戏启动与存档）。

## 构建启动器

启动器为 .NET 10 WPF 应用，自包含单文件发布
（`SelfContained` + `PublishSingleFile` + 单文件压缩 + 原生库自解压），
运行时随包打包，用户机器没有 .NET 10 也能运行。
不启用裁剪（`PublishTrimmed=false`）：WPF 官方不支持裁剪，
强行裁剪有运行时崩溃风险。

```powershell
# 在仓库根目录执行（Windows / PowerShell）
dotnet publish src/PapasLauncher -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -p:EnableCompressionInSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:PublishTrimmed=false `
  -o build\stage
```

产物为 `build\stage\PapasLauncher.exe`（程序集名见 csproj 的
`AssemblyName`；自包含单文件，体积数十 MB 属正常，
首次启动会把运行时解压到 `%TEMP%\.net` 复用）。
下文与安装脚本默认启动器文件名为 `老爹系列启动器.exe`：
暂存时把产物改名为该名，或打包时用
`makensis /DLAUNCHER_EXE=PapasLauncher.exe` 指定实际文件名，
二选一保持一致即可。

仅编译检查（不发布）可用：

```powershell
dotnet build src/PapasLauncher -c Release
```

## 自备游戏载荷

游戏版权归 **Flipline Studios** 所有（见文末「版权声明」）。
请只使用你**合法取得**的游戏文件（例如你购买的正版游戏本体），
不要把载荷提交到本仓库，也不要通过本项目分发游戏文件。

载荷按语言放两个目录，文件名固定为 `{id}.swf`（id 与源码中游戏清单一致）：

```
build/stage/
├─ 老爹系列启动器.exe
├─ Payload/          简体中文版载荷：{id}.swf
├─ PayloadEn/        English 原版载荷：{id}.swf
└─ 说明.txt          可选，随安装包一起装到安装目录
```

- 两个目录可只备其一；缺失的语言在启动器里切换过去时会提示载荷缺失。
- 便携运行同理：把 `Payload/`、`PayloadEn/` 放在启动器 exe 同目录即可，
  不必打包安装程序。
- 载荷更新后重新打包即可；安装脚本对载荷目录用 `/nonfatal`，
  暂存目录里没有载荷时也能构建出纯启动器安装包。

## 自备 Ruffle

Flash 版游戏通过 [Ruffle](https://ruffle.rs/) 运行。
Ruffle 是独立的开源项目，本仓库不包含其二进制；构建时请自行从官网
（https://ruffle.rs/downloads ）下载 Windows 版 `ruffle.exe`，
并遵守 Ruffle 自身的许可条款（分发时保留其许可与版权声明）。

放置方式与源码约定一致，二选一：

1. **内嵌进启动器 exe**（默认方案）：把 `ruffle.exe` 放到源码约定的嵌入位置
   重新发布，启动器首次游玩时解包到缓存
   `%LOCALAPPDATA%\PapasLauncher\cache\`。这样安装目录更干净，
   代价是 exe 变大。
2. **随包分发**：把 `ruffle.exe` 放进 `build/stage/`，
   并在 `installer/setup.nsi` 主组件中取消注释/添加对应的 `File` 行
   （脚本内已留注释说明），卸载时也需同步删除。

无论哪种方式，都不要把 `ruffle.exe` 提交进仓库（已被 `.gitignore` 排除）。

## 打包安装程序（NSIS）

安装脚本为 [`installer/setup.nsi`](../installer/setup.nsi)，特性：

- 向导语言按系统默认 UI 语言自动选择（中文系统 → 简体中文，其他 → English），
  不弹语言选择框；并预写 `%LOCALAPPDATA%\PapasLauncher\settings.json`
  初始语言（**已有设置不覆盖**，升级/重装不冲掉收藏与统计）。
- 自定义安装路径，默认每用户目录
  `%LOCALAPPDATA%\Programs\老爹系列启动器`，免 UAC；
  装到 `Program Files` 等受保护目录需以管理员身份运行安装程序。
- 桌面快捷方式、开始菜单快捷方式、两种语言载荷均为可选组件。
- 卸载信息写 HKCU 注册表项
  （`HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\PapasLauncher`）；
  卸载删安装目录/快捷方式/注册表，询问是否删设置与缓存，
  游戏存档（`%APPDATA%\ruffle\SharedObjects\`）始终保留。
- 压缩用 zlib：SWF 本身已压缩、基本不可再压，
  LZMA 对数百 MB 载荷编码极慢且收益可忽略。

构建命令：

```powershell
# Windows：确保 build\stage\ 已按上文暂存好
makensis installer\setup.nsi
# 产物：build\老爹系列启动器3.0_Setup.exe
```

可覆盖的定义（`makensis /DNAME=value installer\setup.nsi`）：

| 定义 | 默认值 | 说明 |
|---|---|---|
| `APP_VERSION` | `3.0` | 显示版本号（向导标题、卸载项、安装包文件名） |
| `APP_VERSION_FULL` | `3.0.0.0` | 安装包文件版本资源（四段式） |
| `STAGE_DIR` | `..\build\stage` | 暂存目录（含启动器 exe，可选载荷与说明） |
| `LAUNCHER_EXE` | `老爹系列启动器.exe` | 启动器 exe 文件名 |
| `OUTFILE` | `..\build\老爹系列启动器${APP_VERSION}_Setup.exe` | 安装包输出路径 |

Linux 交叉构建注意：

- `LANG` 必须为 UTF-8（如 `LANG=C.UTF-8 makensis installer/setup.nsi`），
  否则中文路径/文件名会变成 `??` 甚至导致 makensis 崩溃。
- makensis 会在 `/tmp` 缓冲压缩数据且忽略 `TMPDIR`；
  载荷较大时确保 `/tmp` 空间充足（tmpfs 过小会写满失败），
  必要时把更大的 tmpfs 挂到 `/tmp` 再打包。

## 发布前检查清单

- [ ] 仓库内无 `*.swf`、无 `Payload/` / `PayloadEn/`、无 `ruffle.exe`、
      无游戏图标原图、无构建产物与安装包（`git status` 应干净）。
- [ ] 启动器在无载荷时能打开并给出载荷缺失提示；放入自备载荷后可正常启动游戏。
- [ ] Windows 10 / 11 实机：毛玻璃（或回退实色）、中英界面切换、
      向导语言与初始语言、快捷方式、卸载（存档保留）均正常。
- [ ] 若随包分发 Ruffle，已附其许可与版权声明。

## 版权声明

- 「老爹系列」（Papa's 系列）游戏、其名称、美术与相关知识产权归
  **Flipline Studios** 所有。本仓库不包含任何游戏本体、SWF 文件或
  游戏图标原图，也不主张对上述内容的任何权利；
  构建者与使用者须自备合法取得的游戏文件，并自行承担使用方式的合规责任。
- Ruffle 版权归其作者所有，按其自身许可分发；本仓库不包含 Ruffle 二进制。
- 本仓库的启动器代码按 MIT 许可开源（Copyright © 2026 aiTT816，见
  [LICENSE](../LICENSE)）。MIT 许可仅覆盖启动器代码，
  不覆盖游戏、Ruffle 或其他第三方内容。
- 本项目为非官方的爱好者作品，与 Flipline Studios 无隶属或背书关系。
