using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using PapasLauncher.Models;

namespace PapasLauncher.Services;

/// <summary>
/// Light/dark theming by mutating the shared brushes declared in App.xaml.
/// When glass is enabled the background/surface brushes become translucent so
/// the acrylic backdrop shows through; otherwise they are fully opaque.
/// </summary>
public static class ThemeService
{
    public static bool IsSystemDark()
    {
        try
        {
            object? value = Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme",
                1);
            return value is int light && light == 0;
        }
        catch
        {
            return false;
        }
    }

    public static bool ResolveDark(ThemeMode mode)
    {
        return mode switch
        {
            ThemeMode.Light => false,
            ThemeMode.Dark => true,
            _ => IsSystemDark(),
        };
    }

    /// <returns>True when the dark palette was applied.</returns>
    public static bool Apply(ThemeMode mode, bool glassEnabled)
    {
        bool dark = ResolveDark(mode);
        byte backgroundAlpha = glassEnabled ? (byte)0xB8 : (byte)0xFF;
        byte surfaceAlpha = glassEnabled ? (byte)0xE0 : (byte)0xFF;

        if (dark)
        {
            SetBrush("AppBackgroundBrush", WithAlpha("#14171D", backgroundAlpha));
            SetBrush("SurfaceBrush", WithAlpha("#1F242E", surfaceAlpha));
            SetBrush("SurfaceAltBrush", WithAlpha("#2A303C", surfaceAlpha));
            SetBrush("TextPrimaryBrush", "#F2F4F8");
            SetBrush("TextSecondaryBrush", "#A7B0BF");
            SetBrush("BorderBrush", "#343C4A");
            SetBrush("AccentBrush", "#F07D3A");
            SetBrush("OnAccentBrush", "#FFFFFF");
            SetBrush("HoverBrush", "#262C37");
            SetBrush("ChipBrush", "#2A303C");
            SetBrush("DangerBrush", "#E57373");
            SetBrush("FavoriteBrush", "#F5A623");
        }
        else
        {
            SetBrush("AppBackgroundBrush", WithAlpha("#F3F5F9", backgroundAlpha));
            SetBrush("SurfaceBrush", WithAlpha("#FFFFFF", surfaceAlpha));
            SetBrush("SurfaceAltBrush", WithAlpha("#E8ECF3", surfaceAlpha));
            SetBrush("TextPrimaryBrush", "#1B1F27");
            SetBrush("TextSecondaryBrush", "#5C6575");
            SetBrush("BorderBrush", "#D5DBE6");
            SetBrush("AccentBrush", "#E86A2C");
            SetBrush("OnAccentBrush", "#FFFFFF");
            SetBrush("HoverBrush", "#EEF1F7");
            SetBrush("ChipBrush", "#E8ECF3");
            SetBrush("DangerBrush", "#C0392B");
            SetBrush("FavoriteBrush", "#F5A623");
        }

        return dark;
    }

    private static Color WithAlpha(string hex, byte alpha)
    {
        Color color = (Color)ColorConverter.ConvertFromString(hex);
        color.A = alpha;
        return color;
    }

    private static void SetBrush(string key, string hex)
    {
        SetBrush(key, (Color)ColorConverter.ConvertFromString(hex));
    }

    private static void SetBrush(string key, Color color)
    {
        ResourceDictionary resources = Application.Current.Resources;
        if (resources[key] is SolidColorBrush brush && !brush.IsFrozen)
        {
            // Mutating in place updates every DynamicResource consumer.
            brush.Color = color;
        }
        else
        {
            resources[key] = new SolidColorBrush(color);
        }
    }
}
