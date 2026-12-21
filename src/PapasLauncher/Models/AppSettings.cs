namespace PapasLauncher.Models;

public enum ThemeMode
{
    Auto,
    Light,
    Dark,
}

public enum AppLanguage
{
    Zh,
    En,
}

/// <summary>Persisted to %LOCALAPPDATA%\PapasLauncher\settings.json.</summary>
public sealed class AppSettings
{
    public ThemeMode Theme { get; set; } = ThemeMode.Auto;

    public bool GlassEnabled { get; set; } = true;

    /// <summary>
    /// Null only before the first run; SettingsStore then fills it from the
    /// system UI language and persists the result.
    /// </summary>
    public AppLanguage? Language { get; set; }

    public List<string> Favorites { get; set; } = new();

    public Dictionary<string, PlayStats> Stats { get; set; } = new();

    /// <summary>Game id chosen for the "today's menu" card.</summary>
    public string? TodayPickId { get; set; }

    /// <summary>Local date (yyyy-MM-dd) the today pick belongs to.</summary>
    public string? TodayPickDate { get; set; }
}

public sealed class PlayStats
{
    public int PlayCount { get; set; }

    public double TotalSeconds { get; set; }

    public DateTime? LastPlayedUtc { get; set; }
}
