using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using PapasLauncher.Models;
using PapasLauncher.Services;

namespace PapasLauncher.ViewModels;

/// <summary>Bindable card state for one game; refreshed in place so the grid keeps its scroll position.</summary>
public sealed class GameCardViewModel : INotifyPropertyChanged
{
    private static readonly Brush InstalledBrush = Frozen("#2E9E5B");
    private static readonly Brush MissingBrush = Frozen("#C0392B");
    private static readonly Brush FavoriteOnBrush = Frozen("#F5A623");
    private static readonly Brush FavoriteOffBrush = Frozen("#9AA3B2");

    public GameCardViewModel(GameInfo game)
    {
        Game = game;
    }

    public GameInfo Game { get; }

    public string Id => Game.Id;

    public Brush IconBrush => Game.IconBrush;

    public string DisplayName { get; private set; } = string.Empty;
    public string Subtitle { get; private set; } = string.Empty;
    public string Meta { get; private set; } = string.Empty;
    public string Glyph { get; private set; } = string.Empty;
    public string StatsText { get; private set; } = string.Empty;
    public string LastPlayedText { get; private set; } = string.Empty;
    public string InstalledText { get; private set; } = string.Empty;
    public string PlayText { get; private set; } = string.Empty;

    public bool IsFavorite { get; private set; }
    public bool IsInstalled { get; private set; }
    public DateTime? LastPlayedUtc { get; private set; }

    public string FavoriteGlyph => IsFavorite ? "★" : "☆";

    public Brush FavoriteBrush => IsFavorite ? FavoriteOnBrush : FavoriteOffBrush;

    public Brush InstalledBrushValue => IsInstalled ? InstalledBrush : MissingBrush;

    public void Refresh(AppSettings settings, AppLanguage language)
    {
        settings.Stats.TryGetValue(Game.Id, out PlayStats? stats);

        DisplayName = L.GameName(Game);
        Subtitle = L.GameSubtitle(Game);
        Meta = $"{Game.Year} · {L.KindName(Game.Kind)}";
        Glyph = L.GameGlyph(Game);
        PlayText = L.T("Play");
        IsFavorite = settings.Favorites.Contains(Game.Id);
        IsInstalled = GameLauncher.IsInstalled(Game, language);
        InstalledText = IsInstalled ? L.T("Installed") : L.T("NotInstalled");
        LastPlayedUtc = stats?.LastPlayedUtc;

        int playCount = stats?.PlayCount ?? 0;
        double totalSeconds = stats?.TotalSeconds ?? 0;
        StatsText = L.F("StatsLine", playCount, L.FormatDuration(totalSeconds));
        LastPlayedText = LastPlayedUtc is DateTime last
            ? L.F("LastPlayed", last.ToLocalTime().ToString("yyyy-MM-dd HH:mm"))
            : L.T("NeverPlayed");

        OnPropertyChanged(string.Empty); // refresh every binding
    }

    public bool MatchesSearch(string search)
    {
        if (search.Length == 0)
        {
            return true;
        }

        return Contains(Game.NameZh, search)
               || Contains(Game.NameEn, search)
               || Contains(Game.Id, search)
               || Contains(Game.Year.ToString(), search)
               || Contains(L.KindName(Game.Kind), search);
    }

    private static bool Contains(string value, string search)
    {
        return value.Contains(search, StringComparison.OrdinalIgnoreCase);
    }

    private static Brush Frozen(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
