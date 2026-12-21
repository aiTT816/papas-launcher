using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using PapasLauncher.Models;

namespace PapasLauncher.Services;

/// <summary>
/// Settings and cache live under %LOCALAPPDATA%\PapasLauncher so the launcher
/// also works when installed into a read-only folder.
/// </summary>
public static class SettingsStore
{
    private static readonly object Gate = new();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public static string AppDataDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PapasLauncher");

    public static string SettingsPath => Path.Combine(AppDataDir, "settings.json");

    /// <summary>Ruffle cache is mapped to %LOCALAPPDATA%\PapasLauncher\cache.</summary>
    public static string CacheDir => Path.Combine(AppDataDir, "cache");

    public static AppSettings Load()
    {
        AppSettings settings;
        try
        {
            if (File.Exists(SettingsPath))
            {
                string json = File.ReadAllText(SettingsPath);
                settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
            }
            else
            {
                settings = new AppSettings();
            }
        }
        catch
        {
            // A corrupt settings file should never block startup.
            settings = new AppSettings();
        }

        settings.Favorites ??= new List<string>();
        settings.Stats ??= new Dictionary<string, PlayStats>();

        if (settings.Language is null)
        {
            // First run: follow the system UI language, then persist the choice.
            string uiLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            settings.Language = string.Equals(uiLanguage, "zh", StringComparison.OrdinalIgnoreCase)
                ? AppLanguage.Zh
                : AppLanguage.En;
            Save(settings);
        }

        return settings;
    }

    public static void Save(AppSettings settings)
    {
        lock (Gate)
        {
            try
            {
                Directory.CreateDirectory(AppDataDir);
                string tempPath = SettingsPath + ".tmp";
                File.WriteAllText(tempPath, JsonSerializer.Serialize(settings, JsonOptions));
                File.Move(tempPath, SettingsPath, overwrite: true);
            }
            catch
            {
                // Persistence failures (read-only profile, disk full, ...) must
                // not crash the launcher; the in-memory settings still apply.
            }
        }
    }

    public static long CacheSizeBytes()
    {
        try
        {
            if (!Directory.Exists(CacheDir))
            {
                return 0;
            }

            long total = 0;
            foreach (string file in Directory.EnumerateFiles(CacheDir, "*", SearchOption.AllDirectories))
            {
                try
                {
                    total += new FileInfo(file).Length;
                }
                catch
                {
                    // Ignore files that vanish or cannot be stat'ed.
                }
            }

            return total;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>Deletes cache contents. Returns bytes freed and files kept (in use).</summary>
    public static (long FreedBytes, int KeptFiles) ClearCache()
    {
        long freed = 0;
        int kept = 0;

        try
        {
            Directory.CreateDirectory(CacheDir);

            foreach (string file in Directory.EnumerateFiles(CacheDir, "*", SearchOption.AllDirectories))
            {
                try
                {
                    long length = new FileInfo(file).Length;
                    File.Delete(file);
                    freed += length;
                }
                catch
                {
                    kept++;
                }
            }

            // Remove now-empty subdirectories, deepest first.
            foreach (string dir in Directory
                         .EnumerateDirectories(CacheDir, "*", SearchOption.AllDirectories)
                         .OrderByDescending(d => d.Length))
            {
                try
                {
                    Directory.Delete(dir, recursive: false);
                }
                catch
                {
                    // Non-empty (kept files) or in use; leave it.
                }
            }
        }
        catch
        {
            // Best effort only.
        }

        return (freed, kept);
    }
}
