using System.Diagnostics;
using System.IO;
using PapasLauncher.Models;

namespace PapasLauncher.Services;

public enum LaunchErrorKind
{
    RuffleMissing,
    PayloadMissing,
}

public sealed class LaunchException : Exception
{
    public LaunchException(LaunchErrorKind kind, string expectedPath)
        : base($"{kind}: {expectedPath}")
    {
        Kind = kind;
        ExpectedPath = expectedPath;
    }

    public LaunchErrorKind Kind { get; }

    public string ExpectedPath { get; }
}

/// <summary>
/// Finds the user-supplied ruffle.exe and payload SWF and starts the game.
/// Search order for Ruffle: {app}\ruffle\ruffle.exe, then PATH.
/// Payload: {app}\Payload\{id}.swf (Chinese) or {app}\PayloadEn\{id}.swf (English).
/// </summary>
public static class GameLauncher
{
    private static readonly Dictionary<string, bool> CacheDirectorySupport = new();

    public static string AppDirectory => AppContext.BaseDirectory;

    public static string PayloadDirectory(AppLanguage language)
    {
        return Path.Combine(AppDirectory, language == AppLanguage.Zh ? "Payload" : "PayloadEn");
    }

    public static string PayloadPath(GameInfo game, AppLanguage language)
    {
        return Path.Combine(PayloadDirectory(language), game.Id + ".swf");
    }

    public static bool IsInstalled(GameInfo game, AppLanguage language)
    {
        return File.Exists(PayloadPath(game, language));
    }

    public static int InstalledCount(AppLanguage language)
    {
        int count = 0;
        foreach (GameInfo game in GameCatalog.All)
        {
            if (IsInstalled(game, language))
            {
                count++;
            }
        }

        return count;
    }

    public static string BundledRufflePath => Path.Combine(AppDirectory, "ruffle", "ruffle.exe");

    public static string? FindRuffle()
    {
        if (File.Exists(BundledRufflePath))
        {
            return BundledRufflePath;
        }

        string? pathVariable = Environment.GetEnvironmentVariable("PATH");
        if (!string.IsNullOrEmpty(pathVariable))
        {
            foreach (string entry in pathVariable.Split(';'))
            {
                string dir = entry.Trim().Trim('"');
                if (dir.Length == 0)
                {
                    continue;
                }

                try
                {
                    string candidate = Path.Combine(dir, "ruffle.exe");
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                }
                catch
                {
                    // Malformed PATH entry; skip it.
                }
            }
        }

        return null;
    }

    /// <summary>Starts Ruffle for the game and returns the running process.</summary>
    public static Process Launch(GameInfo game, AppLanguage language)
    {
        string? ruffle = FindRuffle();
        if (ruffle is null)
        {
            throw new LaunchException(LaunchErrorKind.RuffleMissing, BundledRufflePath);
        }

        string payload = PayloadPath(game, language);
        if (!File.Exists(payload))
        {
            throw new LaunchException(LaunchErrorKind.PayloadMissing, payload);
        }

        Directory.CreateDirectory(SettingsStore.CacheDir);

        var startInfo = new ProcessStartInfo
        {
            FileName = ruffle,
            WorkingDirectory = AppDirectory,
            UseShellExecute = false,
        };

        // Map Ruffle's cache to %LOCALAPPDATA%\PapasLauncher\cache when the
        // installed build supports it; older builds reject unknown flags, so
        // probe --help first instead of assuming.
        if (SupportsCacheDirectory(ruffle))
        {
            startInfo.ArgumentList.Add("--cache-directory");
            startInfo.ArgumentList.Add(SettingsStore.CacheDir);
        }

        startInfo.ArgumentList.Add(payload);

        Process? process = Process.Start(startInfo);
        if (process is null)
        {
            throw new InvalidOperationException("Process.Start returned null.");
        }

        return process;
    }

    private static bool SupportsCacheDirectory(string rufflePath)
    {
        lock (CacheDirectorySupport)
        {
            if (CacheDirectorySupport.TryGetValue(rufflePath, out bool cached))
            {
                return cached;
            }
        }

        bool supported = ProbeCacheDirectorySupport(rufflePath);

        lock (CacheDirectorySupport)
        {
            CacheDirectorySupport[rufflePath] = supported;
        }

        return supported;
    }

    private static bool ProbeCacheDirectorySupport(string rufflePath)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = rufflePath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            startInfo.ArgumentList.Add("--help");

            using Process? probe = Process.Start(startInfo);
            if (probe is null)
            {
                return false;
            }

            Task<string> stdout = probe.StandardOutput.ReadToEndAsync();
            Task<string> stderr = probe.StandardError.ReadToEndAsync();

            if (!probe.WaitForExit(3000))
            {
                try
                {
                    probe.Kill(entireProcessTree: true);
                }
                catch
                {
                    // Already gone.
                }

                return false;
            }

            string output = stdout.GetAwaiter().GetResult() + stderr.GetAwaiter().GetResult();
            return output.Contains("--cache-directory", StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    }
}
