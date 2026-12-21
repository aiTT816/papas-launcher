using PapasLauncher.Models;

namespace PapasLauncher.Services;

/// <summary>
/// Minimal two-language string table. Switching language re-renders the whole
/// UI and also switches the payload folder (Payload / PayloadEn).
/// </summary>
public static class L
{
    public static AppLanguage Current { get; set; } = AppLanguage.Zh;

    public static bool IsZh => Current == AppLanguage.Zh;

    public static string T(string key)
    {
        if (Strings.TryGetValue(key, out (string Zh, string En) value))
        {
            return IsZh ? value.Zh : value.En;
        }

        return key;
    }

    public static string F(string key, params object[] args)
    {
        return string.Format(T(key), args);
    }

    public static string GameName(GameInfo game) => IsZh ? game.NameZh : game.NameEn;

    public static string GameSubtitle(GameInfo game) => IsZh ? game.NameEn : game.NameZh;

    public static string GameGlyph(GameInfo game) => IsZh ? game.GlyphZh : game.GlyphEn;

    public static string KindName(GameKind kind)
    {
        return kind == GameKind.Deluxe ? T("KindDeluxe") : T("KindFlash");
    }

    public static string FormatDuration(double totalSeconds)
    {
        long seconds = (long)Math.Round(totalSeconds);
        if (seconds < 60)
        {
            return F("DurationSeconds", seconds);
        }

        long minutes = seconds / 60;
        if (minutes < 60)
        {
            return F("DurationMinutes", minutes);
        }

        return F("DurationHoursMinutes", minutes / 60, minutes % 60);
    }

    public static string FormatBytes(long bytes)
    {
        if (bytes < 1024)
        {
            return $"{bytes} B";
        }

        if (bytes < 1024 * 1024)
        {
            return $"{bytes / 1024.0:0.0} KB";
        }

        if (bytes < 1024L * 1024 * 1024)
        {
            return $"{bytes / (1024.0 * 1024):0.0} MB";
        }

        return $"{bytes / (1024.0 * 1024 * 1024):0.00} GB";
    }

    private static readonly Dictionary<string, (string Zh, string En)> Strings = new()
    {
        ["AppTitle"] = ("老爹系列启动器", "Papa's Launcher"),
        ["AppSubtitle"] = ("17 款游戏 · 本地 Ruffle 运行", "17 games · runs on local Ruffle"),
        ["LogoGlyph"] = ("老", "P"),
        ["SearchPlaceholder"] = ("搜索游戏名称、年份…", "Search by name or year…"),
        ["Settings"] = ("设置", "Settings"),
        ["Back"] = ("← 返回", "← Back"),
        ["LanguageToggle"] = ("EN", "中文"),

        ["TodayMenu"] = ("今日菜单", "Today's Menu"),
        ["TodayHint"] = ("每天随机推荐一款，也可以换一个。", "A random pick for today. Shuffle for another."),
        ["Shuffle"] = ("换一个", "Shuffle"),
        ["Play"] = ("开始游戏", "Play"),
        ["Favorite"] = ("收藏", "Favorite"),
        ["Favorited"] = ("已收藏", "Favorited"),

        ["FilterAll"] = ("全部", "All"),
        ["FilterFavorites"] = ("收藏", "Favorites"),
        ["FilterRecent"] = ("最近游玩", "Recent"),
        ["FilterFlash"] = ("Flash 版", "Flash"),
        ["FilterDeluxe"] = ("豪华版", "Deluxe"),
        ["NoResults"] = ("没有符合条件的游戏。", "No games match your filter."),
        ["Summary"] = ("共游玩 {0} 次 · 累计 {1} · 收藏 {2} 款", "{0} plays · {1} total · {2} favorites"),

        ["KindFlash"] = ("Flash 版", "Flash"),
        ["KindDeluxe"] = ("豪华版", "Deluxe"),
        ["Installed"] = ("已就绪", "Ready"),
        ["NotInstalled"] = ("未找到游戏文件", "Game file not found"),
        ["StatsLine"] = ("游玩 {0} 次 · {1}", "{0} plays · {1}"),
        ["NeverPlayed"] = ("尚未游玩", "Not played yet"),
        ["LastPlayed"] = ("上次游玩 {0}", "Last played {0}"),
        ["DurationSeconds"] = ("{0} 秒", "{0}s"),
        ["DurationMinutes"] = ("{0} 分钟", "{0} min"),
        ["DurationHoursMinutes"] = ("{0} 小时 {1} 分钟", "{0}h {1}m"),

        ["FooterNote"] = (
            "开源版不含游戏 SWF、原版图标与 Ruffle 本体；图标为渐变占位图。请将游戏文件放入 Payload（中文）/ PayloadEn（英文），将 ruffle.exe 放入 ruffle 文件夹或加入 PATH。",
            "This open-source build ships no game SWF files, no original artwork and no Ruffle binary; icons are gradient placeholders. Put game files in Payload (Chinese) / PayloadEn (English) and ruffle.exe in the ruffle folder or on PATH."),

        ["SettingsTitle"] = ("设置", "Settings"),
        ["Appearance"] = ("外观", "Appearance"),
        ["Theme"] = ("主题", "Theme"),
        ["ThemeAuto"] = ("跟随系统", "Follow system"),
        ["ThemeLight"] = ("浅色", "Light"),
        ["ThemeDark"] = ("深色", "Dark"),
        ["Glass"] = ("毛玻璃效果", "Glass (acrylic) effect"),
        ["GlassHint"] = ("Windows 11 使用 DWM 亚克力，Windows 10 使用系统亚克力模糊；不支持时自动回退为不透明背景。", "Uses DWM acrylic on Windows 11 and system acrylic blur on Windows 10; falls back to an opaque background when unavailable."),
        ["GlassUnavailable"] = ("当前系统不支持毛玻璃，已回退为不透明背景。", "Glass is not available on this system; using an opaque background."),
        ["Language"] = ("语言", "Language"),
        ["LanguageHint"] = ("切换语言会同时切换界面与游戏文件目录（Payload / PayloadEn）。", "Switching language changes both the UI and the game folder (Payload / PayloadEn)."),

        ["Data"] = ("数据", "Data"),
        ["Cache"] = ("缓存", "Cache"),
        ["CacheHint"] = ("Ruffle 缓存映射到此目录（通过 --cache-directory 传入，旧版 Ruffle 不支持时自动跳过）。清除缓存不会删除游戏存档。", "Ruffle's cache is mapped here (passed via --cache-directory when the installed Ruffle supports it). Clearing the cache does not delete game saves."),
        ["CacheSize"] = ("当前大小：{0}", "Current size: {0}"),
        ["ClearCache"] = ("清除缓存", "Clear cache"),
        ["ClearCacheConfirm"] = ("确定要清除缓存吗？游戏存档不会被删除。", "Clear the cache? Game saves will not be deleted."),
        ["CacheCleared"] = ("缓存已清除，释放 {0}。", "Cache cleared, freed {0}."),
        ["CacheClearPartial"] = ("缓存已清除，释放 {0}；{1} 个文件被占用未能删除。", "Cache cleared, freed {0}; {1} file(s) were in use and kept."),
        ["OpenCacheFolder"] = ("打开缓存目录", "Open cache folder"),
        ["Stats"] = ("游玩统计", "Play statistics"),
        ["ClearStats"] = ("清除统计", "Clear statistics"),
        ["ClearStatsConfirm"] = ("确定要清除全部游玩次数、时长与最近游玩记录吗？收藏会保留。", "Clear all play counts, durations and recent history? Favorites are kept."),
        ["StatsCleared"] = ("游玩统计已清除。", "Play statistics cleared."),

        ["Runtime"] = ("运行环境", "Runtime"),
        ["OpenAppFolder"] = ("打开程序目录", "Open app folder"),
        ["RuntimeOs"] = ("系统：{0}", "OS: {0}"),
        ["RuntimeDotNet"] = (".NET：{0}（{1}）", ".NET: {0} ({1})"),
        ["RuntimeAppDir"] = ("程序目录：{0}", "App folder: {0}"),
        ["RuntimeRuffle"] = ("Ruffle：{0}", "Ruffle: {0}"),
        ["RuntimeRuffleMissing"] = ("Ruffle：未找到（查找顺序：程序目录\\ruffle\\ruffle.exe → PATH）", "Ruffle: not found (search order: app folder\\ruffle\\ruffle.exe → PATH)"),
        ["RuntimePayload"] = ("游戏目录：{0}（{1}/17 已就绪）", "Game folder: {0} ({1}/17 ready)"),
        ["RuntimeCache"] = ("缓存目录：{0}", "Cache folder: {0}"),
        ["RuntimeSettings"] = ("设置文件：{0}", "Settings file: {0}"),
        ["RuntimeTheme"] = ("当前主题：{0}", "Active theme: {0}"),
        ["ThemeResolvedLight"] = ("浅色", "Light"),
        ["ThemeResolvedDark"] = ("深色", "Dark"),
        ["RuntimeGlassOn"] = ("毛玻璃：已启用", "Glass: on"),
        ["RuntimeGlassOff"] = ("毛玻璃：已关闭", "Glass: off"),
        ["RuntimeGlassFallback"] = ("毛玻璃：不可用，已回退", "Glass: unavailable, fell back"),

        ["Launched"] = ("已启动：{0}", "Launched: {0}"),
        ["Exited"] = ("已退出：{0}，本次游玩 {1}。", "Exited: {0}, session {1}."),
        ["RuffleMissingTitle"] = ("未找到 Ruffle", "Ruffle not found"),
        ["RuffleMissingBody"] = ("没有找到 ruffle.exe。请将它放入程序目录的 ruffle 文件夹，或加入系统 PATH。\n\n期望位置：{0}", "ruffle.exe was not found. Put it in the ruffle folder next to the launcher, or add it to PATH.\n\nExpected at: {0}"),
        ["PayloadMissingTitle"] = ("未找到游戏文件", "Game file not found"),
        ["PayloadMissingBody"] = ("没有找到该游戏的文件。\n\n期望位置：{0}", "The game file was not found.\n\nExpected at: {0}"),
        ["LaunchFailedTitle"] = ("启动失败", "Launch failed"),
        ["ConfirmTitle"] = ("请确认", "Please confirm"),
    };
}
