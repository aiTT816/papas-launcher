; ============================================================================
; 老爹系列游戏启动器 — NSIS 安装脚本
; Papa's Series Game Launcher — NSIS installer script
;
; 本脚本只打包启动器代码的构建产物。游戏载荷（Payload\、PayloadEn\ 下的
; *.swf，版权归 Flipline Studios）与 Ruffle 二进制不在开源仓库内：
; 打包者如需把自备的本地载荷打进安装包，把它们放进暂存目录（见下）即可；
; 载荷目录缺失时脚本仍可构建，只是装出的启动器会提示载荷缺失，
; 用户把自备的 Payload\ / PayloadEn\ 放到启动器同目录后即可游玩。
; 详见 docs/BUILD.md。
;
; The game payloads (Payload\, PayloadEn\ *.swf, (c) Flipline Studios) and
; the Ruffle binary are NOT part of this repository. They are optional local
; files supplied by whoever builds the installer; see docs/BUILD.md.
;
; 构建（在 installer\ 目录下，或用 makensis 指定本文件）：
;   makensis setup.nsi
; 可覆盖的定义（makensis /DNAME=value setup.nsi）：
;   APP_VERSION       显示版本号，默认 3.0
;   STAGE_DIR         暂存目录，默认 ..\build\stage
;                     内含 老爹系列启动器.exe，可选 Payload\、PayloadEn\、说明.txt
;   LAUNCHER_EXE      启动器 exe 文件名
;   OUTFILE           安装包输出路径
; Linux 交叉构建注意：LANG 必须为 UTF-8（如 LANG=C.UTF-8），
; 否则中文路径/文件名会损坏。
; ============================================================================

Unicode True
RequestExecutionLevel user   ; 默认每用户安装免 UAC；装到 Program Files 等
                             ; 受保护目录时请右键以管理员身份运行本安装程序

!include "MUI2.nsh"
!include "LogicLib.nsh"

; ---------------------------------------------------------------------------
; 可覆盖定义
; ---------------------------------------------------------------------------
!ifndef APP_VERSION
  !define APP_VERSION "3.0"
!endif
!ifndef APP_VERSION_FULL
  !define APP_VERSION_FULL "3.0.0.0"
!endif
!ifndef STAGE_DIR
  !define STAGE_DIR "..\build\stage"
!endif
!ifndef LAUNCHER_EXE
  !define LAUNCHER_EXE "老爹系列启动器.exe"
!endif
!ifndef UNINSTALL_EXE
  !define UNINSTALL_EXE "卸载老爹系列启动器.exe"
!endif
!ifndef OUTFILE
  !define OUTFILE "..\build\老爹系列启动器${APP_VERSION}_Setup.exe"
!endif

!define APP_NAME_ZH "老爹系列游戏启动器"
!define APP_NAME_EN "Papa's Series Game Launcher"
!define PUBLISHER "aiTT816"
!define REG_UNINSTALL "Software\Microsoft\Windows\CurrentVersion\Uninstall\PapasLauncher"
!define REG_APP "Software\PapasLauncher"

Name "${APP_NAME_ZH} ${APP_VERSION}"
OutFile "${OUTFILE}"
; 默认每用户目录；向导目录页可改任意盘符/路径。升级时记住上次路径。
InstallDir "$LOCALAPPDATA\Programs\老爹系列启动器"
InstallDirRegKey HKCU "${REG_APP}" "InstallDir"
ShowInstDetails show
ShowUninstDetails show

; SWF 本身已压缩、基本不可再压：zlib 编码/解压都快，
; LZMA 对数百 MB 不可压载荷编码极慢且体积收益可忽略。
SetCompressor zlib

VIProductVersion "${APP_VERSION_FULL}"
VIAddVersionKey "ProductName" "${APP_NAME_EN}"
VIAddVersionKey "FileVersion" "${APP_VERSION_FULL}"
VIAddVersionKey "CompanyName" "${PUBLISHER}"
VIAddVersionKey "FileDescription" "${APP_NAME_EN} Setup"

Var InitialLang   ; "Zh" / "En"，写入 settings.json 的初始语言

; ---------------------------------------------------------------------------
; MUI 界面与页面：欢迎 -> 组件 -> 目录 -> 安装 -> 完成（可选立即运行）
; ---------------------------------------------------------------------------
!define MUI_ABORTWARNING
!define MUI_FINISHPAGE_RUN "$INSTDIR\${LAUNCHER_EXE}"
!define MUI_FINISHPAGE_RUN_TEXT "$(FinishRunText)"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

; 向导语言：简体中文 + English，.onInit 按系统默认 UI 语言自动选择，
; 不弹语言选择框。
!insertmacro MUI_LANGUAGE "SimpChinese"
!insertmacro MUI_LANGUAGE "English"

; ---------------------------------------------------------------------------
; 双语文案
; ---------------------------------------------------------------------------
LangString FinishRunText ${LANG_SIMPCHINESE} "立即运行老爹系列游戏启动器"
LangString FinishRunText ${LANG_ENGLISH} "Run Papa's Series Game Launcher now"

LangString SecMainName ${LANG_SIMPCHINESE} "老爹系列游戏启动器（必选）"
LangString SecMainName ${LANG_ENGLISH} "Papa's Series Game Launcher (required)"
LangString SecMainDesc ${LANG_SIMPCHINESE} "启动器主程序。游戏载荷为自备本地文件，不随开源仓库分发。"
LangString SecMainDesc ${LANG_ENGLISH} "The launcher itself. Game payloads are bring-your-own local files and are not distributed with this repository."

LangString SecDesktopName ${LANG_SIMPCHINESE} "桌面快捷方式"
LangString SecDesktopName ${LANG_ENGLISH} "Desktop shortcut"
LangString SecDesktopDesc ${LANG_SIMPCHINESE} "在桌面创建启动器快捷方式。"
LangString SecDesktopDesc ${LANG_ENGLISH} "Create a launcher shortcut on the desktop."

LangString SecStartMenuName ${LANG_SIMPCHINESE} "开始菜单快捷方式"
LangString SecStartMenuName ${LANG_ENGLISH} "Start Menu shortcuts"
LangString SecStartMenuDesc ${LANG_SIMPCHINESE} "在开始菜单创建启动器与卸载程序快捷方式。"
LangString SecStartMenuDesc ${LANG_ENGLISH} "Create launcher and uninstaller shortcuts in the Start Menu."

LangString SecPayloadZhName ${LANG_SIMPCHINESE} "简体中文游戏载荷 Payload（自备，可选）"
LangString SecPayloadZhName ${LANG_ENGLISH} "Simplified Chinese payloads Payload (bring your own, optional)"
LangString SecPayloadZhDesc ${LANG_SIMPCHINESE} "打包者本地暂存的 Payload\*.swf；构建时缺失则此项为空，装后可自行放入。"
LangString SecPayloadZhDesc ${LANG_ENGLISH} "Locally staged Payload\*.swf from the builder; empty if absent at build time, can be added after install."

LangString SecPayloadEnName ${LANG_SIMPCHINESE} "English 游戏载荷 PayloadEn（自备，可选）"
LangString SecPayloadEnName ${LANG_ENGLISH} "English payloads PayloadEn (bring your own, optional)"
LangString SecPayloadEnDesc ${LANG_SIMPCHINESE} "打包者本地暂存的 PayloadEn\*.swf；构建时缺失则此项为空，装后可自行放入。"
LangString SecPayloadEnDesc ${LANG_ENGLISH} "Locally staged PayloadEn\*.swf from the builder; empty if absent at build time, can be added after install."

LangString AskDeleteData ${LANG_SIMPCHINESE} "是否同时删除设置、收藏、游玩统计与解包缓存？$\r$\n（%LOCALAPPDATA%\PapasLauncher）$\r$\n游戏存档始终保留，不受影响。"
LangString AskDeleteData ${LANG_ENGLISH} "Also delete settings, favorites, play stats and the unpack cache?$\r$\n(%LOCALAPPDATA%\PapasLauncher)$\r$\nGame saves are always kept."

; ---------------------------------------------------------------------------
; 按系统默认 UI 语言选向导语言 + 初始语言：
; 主语言 0x04（中文）-> 简体中文向导 + 软件初始中文；其他 -> English。
; 与启动器便携运行时的兜底规则一致。
; ---------------------------------------------------------------------------
!macro DetectLanguage
  System::Call "kernel32::GetUserDefaultUILanguage()i.r0"
  IntOp $1 $0 & 0x3FF          ; 取主语言 ID
  ${If} $1 == 0x04
    StrCpy $LANGUAGE 2052      ; zh-CN
    StrCpy $InitialLang "Zh"
  ${Else}
    StrCpy $LANGUAGE 1033      ; en-US
    StrCpy $InitialLang "En"
  ${EndIf}
!macroend

Function .onInit
  SetShellVarContext current
  !insertmacro DetectLanguage
FunctionEnd

Function un.onInit
  SetShellVarContext current
  !insertmacro DetectLanguage
FunctionEnd

; ---------------------------------------------------------------------------
; 组件
; ---------------------------------------------------------------------------
Section "$(SecMainName)" SecMain
  SectionIn RO
  SetOutPath "$INSTDIR"

  ; 启动器主程序（自包含单文件，.NET 10 运行时随包打包）。
  ; 如构建时启用了内嵌 Ruffle，Ruffle 已在 exe 内，无需单独文件；
  ; 否则打包者自备的 ruffle.exe 也应放在暂存目录并在此一并 File。
  File "${STAGE_DIR}\${LAUNCHER_EXE}"
  ; File /nonfatal "${STAGE_DIR}\ruffle.exe"   ; 随包分发 Ruffle 时取消注释
  ; 使用说明为可选本地文件，缺失不报错。
  File /nonfatal "${STAGE_DIR}\说明.txt"

  WriteUninstaller "$INSTDIR\${UNINSTALL_EXE}"

  ; 记住安装路径，升级/重装时默认沿用。
  WriteRegStr HKCU "${REG_APP}" "InstallDir" "$INSTDIR"

  ; HKCU 卸载项（每用户安装，不写 HKLM）。
  WriteRegStr HKCU "${REG_UNINSTALL}" "DisplayName" "${APP_NAME_ZH}"
  WriteRegStr HKCU "${REG_UNINSTALL}" "DisplayVersion" "${APP_VERSION}"
  WriteRegStr HKCU "${REG_UNINSTALL}" "Publisher" "${PUBLISHER}"
  WriteRegStr HKCU "${REG_UNINSTALL}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${REG_UNINSTALL}" "DisplayIcon" "$INSTDIR\${LAUNCHER_EXE}"
  WriteRegStr HKCU "${REG_UNINSTALL}" "UninstallString" '"$INSTDIR\${UNINSTALL_EXE}"'
  WriteRegStr HKCU "${REG_UNINSTALL}" "QuietUninstallString" '"$INSTDIR\${UNINSTALL_EXE}" /S'
  WriteRegDWORD HKCU "${REG_UNINSTALL}" "NoModify" 1
  WriteRegDWORD HKCU "${REG_UNINSTALL}" "NoRepair" 1

  ; 预写 settings.json 初始语言（与向导语言一致），已有设置不覆盖，
  ; 以免升级/重装冲掉用户的语言、收藏与统计。
  ; 字段与 src 中 AppSettings.Language（枚举 AppLanguage: Zh/En）对应，
  ; 此处按字符串枚举写入，源码的 JSON 序列化须启用
  ; JsonStringEnumConverter；若源码改用数字枚举（Zh=0、En=1）
  ; 或改了字段名，这里须同步修改。
  ; 注：以管理员身份为其他用户安装时，写入的是管理员自己的
  ; %LOCALAPPDATA%；默认每用户安装无此问题，且启动器无设置文件时
  ; 会按系统语言自行兜底。
  ${IfNot} ${FileExists} "$LOCALAPPDATA\PapasLauncher\settings.json"
    CreateDirectory "$LOCALAPPDATA\PapasLauncher"
    FileOpen $2 "$LOCALAPPDATA\PapasLauncher\settings.json" w
    FileWrite $2 '{"Language":"$InitialLang"}'
    FileClose $2
  ${EndIf}
SectionEnd

Section "$(SecDesktopName)" SecDesktop
  CreateShortCut "$DESKTOP\老爹系列启动器.lnk" "$INSTDIR\${LAUNCHER_EXE}" "" "$INSTDIR\${LAUNCHER_EXE}"
SectionEnd

Section "$(SecStartMenuName)" SecStartMenu
  CreateDirectory "$SMPROGRAMS\老爹系列启动器"
  CreateShortCut "$SMPROGRAMS\老爹系列启动器\老爹系列启动器.lnk" "$INSTDIR\${LAUNCHER_EXE}" "" "$INSTDIR\${LAUNCHER_EXE}"
  CreateShortCut "$SMPROGRAMS\老爹系列启动器\卸载老爹系列启动器.lnk" "$INSTDIR\${UNINSTALL_EXE}"
SectionEnd

; 载荷为打包者自备的本地文件，不入库（.gitignore 已排除 Payload/、
; PayloadEn/、*.swf）。/nonfatal 使暂存目录无载荷时也能构建出
; 纯启动器安装包；用户装后把自备载荷放进同名目录即可。
Section "$(SecPayloadZhName)" SecPayloadZh
  SetOutPath "$INSTDIR\Payload"
  File /nonfatal /r "${STAGE_DIR}\Payload\*.*"
SectionEnd

Section "$(SecPayloadEnName)" SecPayloadEn
  SetOutPath "$INSTDIR\PayloadEn"
  File /nonfatal /r "${STAGE_DIR}\PayloadEn\*.*"
SectionEnd

!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
  !insertmacro MUI_DESCRIPTION_TEXT ${SecMain} $(SecMainDesc)
  !insertmacro MUI_DESCRIPTION_TEXT ${SecDesktop} $(SecDesktopDesc)
  !insertmacro MUI_DESCRIPTION_TEXT ${SecStartMenu} $(SecStartMenuDesc)
  !insertmacro MUI_DESCRIPTION_TEXT ${SecPayloadZh} $(SecPayloadZhDesc)
  !insertmacro MUI_DESCRIPTION_TEXT ${SecPayloadEn} $(SecPayloadEnDesc)
!insertmacro MUI_FUNCTION_DESCRIPTION_END

; ---------------------------------------------------------------------------
; 卸载：删安装目录/快捷方式/注册表；询问是否删设置与缓存；
; 游戏存档（%APPDATA%\ruffle\SharedObjects\）始终保留，绝不触碰。
; ---------------------------------------------------------------------------
Section "Uninstall"
  RMDir /r "$INSTDIR\Payload"
  RMDir /r "$INSTDIR\PayloadEn"
  Delete "$INSTDIR\${LAUNCHER_EXE}"
  Delete "$INSTDIR\说明.txt"
  Delete "$INSTDIR\${UNINSTALL_EXE}"
  RMDir "$INSTDIR"

  Delete "$DESKTOP\老爹系列启动器.lnk"
  Delete "$SMPROGRAMS\老爹系列启动器\老爹系列启动器.lnk"
  Delete "$SMPROGRAMS\老爹系列启动器\卸载老爹系列启动器.lnk"
  RMDir "$SMPROGRAMS\老爹系列启动器"

  DeleteRegKey HKCU "${REG_UNINSTALL}"
  DeleteRegKey HKCU "${REG_APP}"

  MessageBox MB_YESNO|MB_ICONQUESTION "$(AskDeleteData)" /SD IDNO IDYES delete_data
  Goto done
  delete_data:
    RMDir /r "$LOCALAPPDATA\PapasLauncher"
  done:
SectionEnd
