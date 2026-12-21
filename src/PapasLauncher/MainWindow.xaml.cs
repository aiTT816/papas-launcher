using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using PapasLauncher.Models;
using PapasLauncher.Services;
using PapasLauncher.ViewModels;

namespace PapasLauncher;

public partial class MainWindow : Window
{
    private enum GlassState
    {
        Unknown,
        On,
        Off,
        Fallback,
    }

    private sealed class PlaySession
    {
        public required string GameId { get; init; }
        public required Process Process { get; init; }
        public required DateTime StartedUtc { get; init; }
        public DateTime LastCheckpointUtc { get; set; }
    }

    private readonly AppSettings _settings;
    private readonly ObservableCollection<GameCardViewModel> _cards;
    private readonly ICollectionView _view;
    private readonly List<PlaySession> _sessions = new();
    private readonly DispatcherTimer _sessionTimer;

    private string _filter = "All";
    private string _search = string.Empty;
    private bool _initializing;
    private bool _isDark;
    private GlassState _glassState = GlassState.Unknown;

    public MainWindow()
    {
        InitializeComponent();

        _settings = SettingsStore.Load();
        L.Current = _settings.Language ?? AppLanguage.Zh;

        _cards = new ObservableCollection<GameCardViewModel>(
            GameCatalog.All.Select(game => new GameCardViewModel(game)));
        _view = CollectionViewSource.GetDefaultView(_cards);
        _view.Filter = FilterCard;
        GamesItems.ItemsSource = _view;

        EnsureTodayPick();
        SetupSettingsControls();
        ApplyThemeAndGlass();
        RefreshAll();

        _sessionTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
        _sessionTimer.Tick += SessionTimer_Tick;

        SourceInitialized += (_, _) =>
        {
            ApplyThemeAndGlass();
            UpdateSettingsTexts();
        };
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
        Closed += OnClosed;
    }

    private AppLanguage Language => _settings.Language ?? AppLanguage.Zh;

    // ------------------------------------------------------------------ setup

    private void SetupSettingsControls()
    {
        _initializing = true;
        try
        {
            LanguageCombo.ItemsSource = new[] { "简体中文", "English" };
            LanguageCombo.SelectedIndex = Language == AppLanguage.Zh ? 0 : 1;
            GlassCheckBox.IsChecked = _settings.GlassEnabled;
        }
        finally
        {
            _initializing = false;
        }
    }

    private void RefreshAll()
    {
        ApplyLanguageTexts();

        foreach (GameCardViewModel card in _cards)
        {
            card.Refresh(_settings, Language);
        }

        _view.Refresh();
        UpdateEmptyVisibility();
        UpdateFilterButtons();
        UpdateToday();
        UpdateSummary();
        UpdateSettingsTexts();
    }

    private void ApplyLanguageTexts()
    {
        Title = L.T("AppTitle");
        LogoGlyphText.Text = L.T("LogoGlyph");
        TitleText.Text = L.T("AppTitle");
        SubtitleText.Text = L.T("AppSubtitle");
        SearchPlaceholderText.Text = L.T("SearchPlaceholder");
        SearchPlaceholderText.Visibility =
            SearchBox.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        LanguageButton.Content = L.T("LanguageToggle");
        SettingsButton.Content = L.T("Settings");

        TodayLabelText.Text = L.T("TodayMenu");
        TodayHintText.Text = L.T("TodayHint");
        TodayPlayButton.Content = L.T("Play");
        TodayShuffleButton.Content = L.T("Shuffle");

        FilterAllButton.Content = L.T("FilterAll");
        FilterFavoritesButton.Content = L.T("FilterFavorites");
        FilterRecentButton.Content = L.T("FilterRecent");
        FilterFlashButton.Content = L.T("FilterFlash");
        FilterDeluxeButton.Content = L.T("FilterDeluxe");
        FooterText.Text = L.T("FooterNote");

        BackButton.Content = L.T("Back");
        SettingsTitleText.Text = L.T("SettingsTitle");
        AppearanceTitleText.Text = L.T("Appearance");
        ThemeLabelText.Text = L.T("Theme");
        GlassCheckBox.Content = L.T("Glass");
        GlassHintText.Text = L.T("GlassHint");
        GlassUnavailableText.Text = L.T("GlassUnavailable");
        LanguageLabelText.Text = L.T("Language");
        LanguageHintText.Text = L.T("LanguageHint");
        DataTitleText.Text = L.T("Data");
        CacheLabelText.Text = L.T("Cache");
        CacheHintText.Text = L.T("CacheHint");
        ClearCacheButton.Content = L.T("ClearCache");
        OpenCacheButton.Content = L.T("OpenCacheFolder");
        StatsLabelText.Text = L.T("Stats");
        ClearStatsButton.Content = L.T("ClearStats");
        RuntimeTitleText.Text = L.T("Runtime");
        OpenAppFolderButton.Content = L.T("OpenAppFolder");

        _initializing = true;
        try
        {
            ThemeCombo.ItemsSource = new[] { L.T("ThemeAuto"), L.T("ThemeLight"), L.T("ThemeDark") };
            ThemeCombo.SelectedIndex = (int)_settings.Theme;
            LanguageCombo.SelectedIndex = Language == AppLanguage.Zh ? 0 : 1;
            GlassCheckBox.IsChecked = _settings.GlassEnabled;
        }
        finally
        {
            _initializing = false;
        }
    }

    // ------------------------------------------------------------- theme/glass

    private void ApplyThemeAndGlass()
    {
        _isDark = ThemeService.Apply(_settings.Theme, _settings.GlassEnabled);

        IntPtr handle = new WindowInteropHelper(this).Handle;
        if (handle == IntPtr.Zero)
        {
            return; // SourceInitialized will call us again with a real handle.
        }

        bool applied = GlassEffect.Apply(this, _settings.GlassEnabled, _isDark);
        if (_settings.GlassEnabled && !applied)
        {
            // Fall back to fully opaque brushes so text stays readable.
            ThemeService.Apply(_settings.Theme, glassEnabled: false);
            _glassState = GlassState.Fallback;
        }
        else
        {
            _glassState = _settings.GlassEnabled ? GlassState.On : GlassState.Off;
        }
    }

    private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (_settings.Theme != ThemeMode.Auto)
        {
            return;
        }

        Dispatcher.BeginInvoke(() =>
        {
            ApplyThemeAndGlass();
            UpdateSettingsTexts();
        });
    }

    // ------------------------------------------------------------------- today

    private void EnsureTodayPick()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        if (_settings.TodayPickDate == today
            && _settings.TodayPickId is not null
            && GameCatalog.Find(_settings.TodayPickId) is not null)
        {
            return;
        }

        int seed = 17;
        foreach (char c in today)
        {
            seed = seed * 31 + c;
        }

        var random = new Random(seed);
        _settings.TodayPickId = GameCatalog.All[random.Next(GameCatalog.All.Count)].Id;
        _settings.TodayPickDate = today;
        SettingsStore.Save(_settings);
    }

    private GameInfo TodayGame =>
        GameCatalog.Find(_settings.TodayPickId ?? string.Empty) ?? GameCatalog.All[0];

    private void UpdateToday()
    {
        GameInfo game = TodayGame;
        TodayIconBorder.Background = game.IconBrush;
        TodayGlyphText.Text = L.GameGlyph(game);
        TodayNameText.Text = L.GameName(game);
        TodayMetaText.Text = $"{L.GameSubtitle(game)} · {game.Year} · {L.KindName(game.Kind)}";

        _settings.Stats.TryGetValue(game.Id, out PlayStats? stats);
        string statsLine = L.F("StatsLine", stats?.PlayCount ?? 0,
            L.FormatDuration(stats?.TotalSeconds ?? 0));
        string lastLine = stats?.LastPlayedUtc is DateTime last
            ? L.F("LastPlayed", last.ToLocalTime().ToString("yyyy-MM-dd HH:mm"))
            : L.T("NeverPlayed");
        TodayStatsText.Text = $"{statsLine} · {lastLine}";

        bool favorite = _settings.Favorites.Contains(game.Id);
        TodayFavoriteButton.Content = favorite
            ? $"★ {L.T("Favorited")}"
            : $"☆ {L.T("Favorite")}";
    }

    private void TodayPlayButton_Click(object sender, RoutedEventArgs e)
    {
        PlayGame(TodayGame.Id);
    }

    private void TodayShuffleButton_Click(object sender, RoutedEventArgs e)
    {
        List<GameInfo> candidates = GameCatalog.All.Where(g => g.Id != TodayGame.Id).ToList();
        GameInfo pick = candidates[Random.Shared.Next(candidates.Count)];
        _settings.TodayPickId = pick.Id;
        _settings.TodayPickDate = DateTime.Now.ToString("yyyy-MM-dd");
        SettingsStore.Save(_settings);
        UpdateToday();
    }

    private void TodayFavoriteButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleFavorite(TodayGame.Id);
    }

    // ------------------------------------------------------------ grid / filter

    private bool FilterCard(object item)
    {
        if (item is not GameCardViewModel card)
        {
            return false;
        }

        if (!card.MatchesSearch(_search))
        {
            return false;
        }

        return _filter switch
        {
            "Favorites" => card.IsFavorite,
            "Recent" => card.LastPlayedUtc is not null,
            "Flash" => card.Game.Kind == GameKind.Flash,
            "Deluxe" => card.Game.Kind == GameKind.Deluxe,
            _ => true,
        };
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        _search = SearchBox.Text.Trim();
        SearchPlaceholderText.Visibility =
            SearchBox.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        _view.Refresh();
        UpdateEmptyVisibility();
    }

    private void FilterButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string filter })
        {
            _filter = filter;
        }

        _view.SortDescriptions.Clear();
        if (_filter == "Recent")
        {
            _view.SortDescriptions.Add(new SortDescription(
                nameof(GameCardViewModel.LastPlayedUtc), ListSortDirection.Descending));
        }

        UpdateFilterButtons();
        _view.Refresh();
        UpdateEmptyVisibility();
    }

    private void UpdateFilterButtons()
    {
        var accent = (Brush)Application.Current.Resources["AccentBrush"];
        var onAccent = (Brush)Application.Current.Resources["OnAccentBrush"];
        var chip = (Brush)Application.Current.Resources["ChipBrush"];
        var text = (Brush)Application.Current.Resources["TextPrimaryBrush"];

        foreach (object child in FilterPanel.Children)
        {
            if (child is Button button && button.Tag is string tag)
            {
                bool selected = tag == _filter;
                button.Background = selected ? accent : chip;
                button.Foreground = selected ? onAccent : text;
            }
        }
    }

    private void UpdateEmptyVisibility()
    {
        bool empty = !_view.Cast<object>().Any();
        EmptyText.Text = L.T("NoResults");
        EmptyText.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
    }

    private string SummaryString()
    {
        int plays = _settings.Stats.Values.Sum(s => s.PlayCount);
        double seconds = _settings.Stats.Values.Sum(s => s.TotalSeconds);
        return L.F("Summary", plays, L.FormatDuration(seconds), _settings.Favorites.Count);
    }

    private void UpdateSummary()
    {
        SummaryText.Text = SummaryString();
    }

    // -------------------------------------------------------------- card actions

    private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string id })
        {
            PlayGame(id);
        }
    }

    private void PlayButton_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is FrameworkElement { Tag: string id })
        {
            PlayGame(id);
        }
    }

    private void FavoriteButton_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is FrameworkElement { Tag: string id })
        {
            ToggleFavorite(id);
        }
    }

    private void ToggleFavorite(string id)
    {
        if (!_settings.Favorites.Remove(id))
        {
            _settings.Favorites.Add(id);
        }

        SettingsStore.Save(_settings);
        RefreshCard(id);
        UpdateSummary();
        UpdateToday();
        _view.Refresh();
        UpdateEmptyVisibility();
    }

    private void RefreshCard(string id)
    {
        foreach (GameCardViewModel card in _cards)
        {
            if (card.Id == id)
            {
                card.Refresh(_settings, Language);
            }
        }
    }

    // ------------------------------------------------------------------ playing

    private void PlayGame(string id)
    {
        GameInfo? game = GameCatalog.Find(id);
        if (game is null)
        {
            return;
        }

        try
        {
            Process process = GameLauncher.Launch(game, Language);

            PlayStats stats = GetOrCreateStats(game.Id);
            stats.PlayCount++;
            stats.LastPlayedUtc = DateTime.UtcNow;
            SettingsStore.Save(_settings);

            var session = new PlaySession
            {
                GameId = game.Id,
                Process = process,
                StartedUtc = DateTime.UtcNow,
                LastCheckpointUtc = DateTime.UtcNow,
            };
            _sessions.Add(session);
            _sessionTimer.Start();

            SetStatus(L.F("Launched", L.GameName(game)));
            RefreshCard(game.Id);
            UpdateSummary();
            UpdateToday();
            _view.Refresh();
            UpdateEmptyVisibility();

            _ = MonitorSessionAsync(session);
        }
        catch (LaunchException ex)
        {
            string title = ex.Kind == LaunchErrorKind.RuffleMissing
                ? L.T("RuffleMissingTitle")
                : L.T("PayloadMissingTitle");
            string body = ex.Kind == LaunchErrorKind.RuffleMissing
                ? L.F("RuffleMissingBody", ex.ExpectedPath)
                : L.F("PayloadMissingBody", ex.ExpectedPath);
            SetStatus(title);
            MessageBox.Show(this, body, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            SetStatus(L.T("LaunchFailedTitle"));
            MessageBox.Show(this, ex.Message, L.T("LaunchFailedTitle"),
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task MonitorSessionAsync(PlaySession session)
    {
        try
        {
            await session.Process.WaitForExitAsync();
        }
        catch
        {
            // Process already gone or inaccessible; still record the session.
        }

        // Continuation runs on the UI thread (captured synchronization context).
        Checkpoint(session);
        _sessions.Remove(session);
        if (_sessions.Count == 0)
        {
            _sessionTimer.Stop();
        }

        session.Process.Dispose();

        GameInfo? game = GameCatalog.Find(session.GameId);
        if (game is not null)
        {
            double sessionSeconds = (DateTime.UtcNow - session.StartedUtc).TotalSeconds;
            SetStatus(L.F("Exited", L.GameName(game), L.FormatDuration(sessionSeconds)));
            RefreshCard(game.Id);
        }

        UpdateSummary();
        UpdateToday();
        _view.Refresh();
        UpdateEmptyVisibility();
    }

    private void SessionTimer_Tick(object? sender, EventArgs e)
    {
        // Checkpoint play time periodically so closing the launcher mid-game
        // loses at most one interval. The game process itself keeps running.
        foreach (PlaySession session in _sessions)
        {
            Checkpoint(session);
            RefreshCard(session.GameId);
        }

        UpdateSummary();
        UpdateToday();
    }

    private void Checkpoint(PlaySession session)
    {
        DateTime now = DateTime.UtcNow;
        double elapsed = (now - session.LastCheckpointUtc).TotalSeconds;
        if (elapsed > 0)
        {
            GetOrCreateStats(session.GameId).TotalSeconds += elapsed;
            session.LastCheckpointUtc = now;
            SettingsStore.Save(_settings);
        }
    }

    private PlayStats GetOrCreateStats(string id)
    {
        if (!_settings.Stats.TryGetValue(id, out PlayStats? stats))
        {
            stats = new PlayStats();
            _settings.Stats[id] = stats;
        }

        return stats;
    }

    // ----------------------------------------------------------------- settings

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        MainView.Visibility = Visibility.Collapsed;
        SettingsView.Visibility = Visibility.Visible;
        UpdateSettingsTexts();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        SettingsView.Visibility = Visibility.Collapsed;
        MainView.Visibility = Visibility.Visible;
    }

    private void LanguageButton_Click(object sender, RoutedEventArgs e)
    {
        SetLanguage(Language == AppLanguage.Zh ? AppLanguage.En : AppLanguage.Zh);
    }

    private void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing || LanguageCombo.SelectedIndex < 0)
        {
            return;
        }

        SetLanguage(LanguageCombo.SelectedIndex == 0 ? AppLanguage.Zh : AppLanguage.En);
    }

    private void SetLanguage(AppLanguage language)
    {
        _settings.Language = language;
        L.Current = language;
        SettingsStore.Save(_settings);
        RefreshAll();
        SetStatus(GameLauncher.PayloadDirectory(language));
    }

    private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing || ThemeCombo.SelectedIndex < 0)
        {
            return;
        }

        _settings.Theme = (ThemeMode)ThemeCombo.SelectedIndex;
        SettingsStore.Save(_settings);
        ApplyThemeAndGlass();
        UpdateSettingsTexts();
    }

    private void GlassCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (_initializing)
        {
            return;
        }

        _settings.GlassEnabled = GlassCheckBox.IsChecked == true;
        SettingsStore.Save(_settings);
        ApplyThemeAndGlass();
        UpdateSettingsTexts();
    }

    private void ClearCacheButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult result = MessageBox.Show(
            this, L.T("ClearCacheConfirm"), L.T("ConfirmTitle"),
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        (long freed, int kept) = SettingsStore.ClearCache();
        SetStatus(kept == 0
            ? L.F("CacheCleared", L.FormatBytes(freed))
            : L.F("CacheClearPartial", L.FormatBytes(freed), kept));
        UpdateSettingsTexts();
    }

    private void ClearStatsButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult result = MessageBox.Show(
            this, L.T("ClearStatsConfirm"), L.T("ConfirmTitle"),
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        _settings.Stats.Clear();
        SettingsStore.Save(_settings);
        RefreshAll();
        SetStatus(L.T("StatsCleared"));
    }

    private void OpenCacheButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFolder(SettingsStore.CacheDir);
    }

    private void OpenAppFolderButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFolder(GameLauncher.AppDirectory);
    }

    private void OpenFolder(string path)
    {
        try
        {
            Directory.CreateDirectory(path);
            Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message);
        }
    }

    private void UpdateSettingsTexts()
    {
        CachePathText.Text = SettingsStore.CacheDir;
        CacheSizeText.Text = L.F("CacheSize", L.FormatBytes(SettingsStore.CacheSizeBytes()));
        StatsSummaryText.Text = SummaryString();
        GlassUnavailableText.Visibility =
            _glassState == GlassState.Fallback ? Visibility.Visible : Visibility.Collapsed;

        string? ruffle = GameLauncher.FindRuffle();
        string glassLine = _glassState switch
        {
            GlassState.On => L.T("RuntimeGlassOn"),
            GlassState.Fallback => L.T("RuntimeGlassFallback"),
            GlassState.Off => L.T("RuntimeGlassOff"),
            _ => _settings.GlassEnabled ? L.T("RuntimeGlassOn") : L.T("RuntimeGlassOff"),
        };

        RuntimeText.Text = string.Join("\n", new[]
        {
            L.F("RuntimeOs", RuntimeInformation.OSDescription),
            L.F("RuntimeDotNet", RuntimeInformation.FrameworkDescription,
                RuntimeInformation.ProcessArchitecture),
            L.F("RuntimeAppDir", GameLauncher.AppDirectory),
            ruffle is not null ? L.F("RuntimeRuffle", ruffle) : L.T("RuntimeRuffleMissing"),
            L.F("RuntimePayload", GameLauncher.PayloadDirectory(Language),
                GameLauncher.InstalledCount(Language)),
            L.F("RuntimeCache", SettingsStore.CacheDir),
            L.F("RuntimeSettings", SettingsStore.SettingsPath),
            L.F("RuntimeTheme", _isDark ? L.T("ThemeResolvedDark") : L.T("ThemeResolvedLight")),
            glassLine,
        });
    }

    // --------------------------------------------------------------------- misc

    private void SetStatus(string text)
    {
        StatusText.Text = text;
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
        _sessionTimer.Stop();

        foreach (PlaySession session in _sessions)
        {
            Checkpoint(session);
        }

        SettingsStore.Save(_settings);
    }
}
