using System.Windows;
using System.Windows.Media;

namespace PapasLauncher.Models;

public enum GameKind
{
    Flash,
    Deluxe,
}

/// <summary>
/// One catalog entry. The icon is a generated placeholder (gradient + first
/// glyph); this project ships no original game artwork.
/// </summary>
public sealed class GameInfo
{
    public required string Id { get; init; }
    public required string NameZh { get; init; }
    public required string NameEn { get; init; }
    public required int Year { get; init; }
    public required GameKind Kind { get; init; }

    /// <summary>Glyph shown on the placeholder icon in Chinese UI.</summary>
    public required string GlyphZh { get; init; }

    /// <summary>Glyph shown on the placeholder icon in English UI.</summary>
    public required string GlyphEn { get; init; }

    /// <summary>Placeholder gradient start color, as a hex string such as "#E86A2C".</summary>
    public required string Color1 { get; init; }

    /// <summary>Placeholder gradient end color, as a hex string such as "#B33A1F".</summary>
    public required string Color2 { get; init; }

    private Brush? _iconBrush;

    public Brush IconBrush => _iconBrush ??= CreateIconBrush();

    private Brush CreateIconBrush()
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1),
        };
        brush.GradientStops.Add(new GradientStop(ParseColor(Color1), 0));
        brush.GradientStops.Add(new GradientStop(ParseColor(Color2), 1));
        brush.Freeze();
        return brush;
    }

    private static Color ParseColor(string hex)
    {
        return (Color)ColorConverter.ConvertFromString(hex);
    }
}
