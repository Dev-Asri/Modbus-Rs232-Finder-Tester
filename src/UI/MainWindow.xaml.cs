using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using ModbusStudio.UI.ViewModels;
using ModbusStudio.UI.Views;
using ScottPlot.Plottables;

namespace ModbusStudio.UI;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly Dictionary<string, (List<double> Xs, List<double> Ys, Scatter Plot)> _series = new();
    private bool _isDisposedOnClose;
    private bool _isDarkTheme;
    private string _currentLanguage = "tr";
    private bool _suppressLanguageChange;
    private HelpWindow? _helpWindow;

    public MainWindow(MainViewModel viewModel)
    {
        _viewModel = viewModel;
        _suppressLanguageChange = true;

        InitializeComponent();
        DataContext = viewModel;

        FitWindowToWorkArea();
        ConfigurePlot();
        _viewModel.TrendPointAdded += OnTrendPointAdded;
        _viewModel.TrendCleared += OnTrendCleared;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        Loaded += MainWindow_Loaded;
        Closing += OnWindowClosing;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        LoadSavedPreferences();
    }

    private void FitWindowToWorkArea()
    {
        Rect workArea = SystemParameters.WorkArea;
        if (workArea.Width > 0 && workArea.Height > 0)
        {
            double maxW = Math.Max(MinWidth, workArea.Width * 0.94);
            double maxH = Math.Max(MinHeight, workArea.Height * 0.92);
            if (Width > maxW) Width = maxW;
            if (Height > maxH) Height = maxH;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(MainViewModel.IsSimulatorRunning) or
            nameof(MainViewModel.IsPolling) or
            nameof(MainViewModel.IsLogging) or
            nameof(MainViewModel.IsRs232Workspace))
        {
            UpdateDynamicActionButtons();
        }
    }

    private void UpdateDynamicActionButtons()
    {
        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        bool isRs232 = _viewModel.IsRs232Workspace;

        if (BtnModeModbus != null && BtnModeRs232 != null)
        {
            if (!isRs232)
            {
                // RS-485 / MODBUS ACTIVE (Bright Electric Blue + Glowing Cyan Border)
                BtnModeModbus.Content = "🟢 ⚡ RS-485 / MODBUS";
                BtnModeModbus.Background = new SolidColorBrush(Color.FromRgb(0x02, 0x84, 0xC7));
                BtnModeModbus.Foreground = Brushes.White;
                BtnModeModbus.BorderBrush = new SolidColorBrush(Color.FromRgb(0x7D, 0xD3, 0xFC));
                BtnModeModbus.BorderThickness = new Thickness(2);
                BtnModeModbus.Opacity = 1.0;

                // RS-232 INACTIVE (Solid Raised Steel Button with Crisp Silver Border - Clearly Clickable!)
                BtnModeRs232.Content = isEn ? "🔘 🖥️ RS-232 / SERIAL" : "🔘 🖥️ RS-232 / SERİ TEST";
                BtnModeRs232.Background = new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55));
                BtnModeRs232.Foreground = new SolidColorBrush(Color.FromRgb(0xF1, 0xF5, 0xF9));
                BtnModeRs232.BorderBrush = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8));
                BtnModeRs232.BorderThickness = new Thickness(1.5);
                BtnModeRs232.Opacity = 1.0;
            }
            else
            {
                // RS-232 / SERIAL ACTIVE (Vibrant Orange + Glowing Amber Border)
                BtnModeRs232.Content = isEn ? "🟢 🖥️ RS-232 / SERIAL" : "🟢 🖥️ RS-232 / SERİ TEST";
                BtnModeRs232.Background = new SolidColorBrush(Color.FromRgb(0xEA, 0x58, 0x0C));
                BtnModeRs232.Foreground = Brushes.White;
                BtnModeRs232.BorderBrush = new SolidColorBrush(Color.FromRgb(0xFD, 0xBA, 0x74));
                BtnModeRs232.BorderThickness = new Thickness(2);
                BtnModeRs232.Opacity = 1.0;

                // RS-485 INACTIVE (Solid Raised Steel Button with Crisp Silver Border - Clearly Clickable!)
                BtnModeModbus.Content = "🔘 ⚡ RS-485 / MODBUS";
                BtnModeModbus.Background = new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55));
                BtnModeModbus.Foreground = new SolidColorBrush(Color.FromRgb(0xF1, 0xF5, 0xF9));
                BtnModeModbus.BorderBrush = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8));
                BtnModeModbus.BorderThickness = new Thickness(1.5);
                BtnModeModbus.Opacity = 1.0;
            }
        }

        if (TopHeaderBorder != null)
        {
            TopHeaderBorder.BorderBrush = new SolidColorBrush(isRs232
                ? Color.FromRgb(0xEA, 0x58, 0x0C)
                : Color.FromRgb(0x02, 0x84, 0xC7));
        }

        // Also tint active Tab headers (Orange for RS-232, Blue for RS-485) so the mode difference is unmistakable
        if (isRs232)
        {
            Resources["TabActiveBg"] = new SolidColorBrush(Color.FromRgb(0xEA, 0x58, 0x0C));
            Resources["TabActiveBorder"] = new SolidColorBrush(Color.FromRgb(0xFB, 0x92, 0x3C));
        }
        else
        {
            Resources["TabActiveBg"] = _isDarkTheme
                ? new SolidColorBrush(Color.FromRgb(0x1E, 0x3A, 0x8A))
                : new SolidColorBrush(Color.FromRgb(0x02, 0x84, 0xC7));
            Resources["TabActiveBorder"] = _isDarkTheme
                ? new SolidColorBrush(Color.FromRgb(0x38, 0xBD, 0xF8))
                : new SolidColorBrush(Color.FromRgb(0x03, 0x69, 0xA1));
        }

        if (BtnTopSimToggle != null)
        {
            BtnTopSimToggle.Content = _viewModel.IsSimulatorRunning
                ? (isEn ? "Stop" : "Durdur")
                : (isEn ? "Start" : "Başlat");
            BtnTopSimToggle.Background = new SolidColorBrush(_viewModel.IsSimulatorRunning
                ? Color.FromRgb(0xEA, 0x58, 0x0C)
                : Color.FromRgb(0x0E, 0xA5, 0xE9));
        }

        if (BtnTogglePolling != null)
        {
            BtnTogglePolling.Content = _viewModel.IsPolling
                ? (isEn ? "⏹ Stop Polling" : "⏹ Okumayı Durdur")
                : (isEn ? "🔄 Start Polling" : "🔄 Döngüsel Oku");
            BtnTogglePolling.Background = new SolidColorBrush(_viewModel.IsPolling
                ? Color.FromRgb(0xDC, 0x26, 0x26)
                : Color.FromRgb(0x16, 0xA3, 0x4A));
        }

        if (BtnToggleLogging != null)
        {
            BtnToggleLogging.Content = _viewModel.IsLogging
                ? (isEn ? "⏹ Stop Logging" : "⏹ Kaydı Durdur")
                : (isEn ? "⏺ Start Logging" : "⏺ Kaydı Başlat");
            BtnToggleLogging.Background = new SolidColorBrush(_viewModel.IsLogging
                ? Color.FromRgb(0xDC, 0x26, 0x26)
                : Color.FromRgb(0x16, 0xA3, 0x4A));
        }
    }

    private async void OnWindowClosing(object? sender, CancelEventArgs e)
    {
        if (_isDisposedOnClose)
            return;

        e.Cancel = true;
        try
        {
            if (_helpWindow is { IsVisible: true })
                _helpWindow.Close();

            await _viewModel.DisposeAsync();
        }
        catch
        {
            // Ensure window always closes cleanly
        }
        finally
        {
            _isDisposedOnClose = true;
            _ = Dispatcher.BeginInvoke(Close);
        }
    }

    private void ConfigurePlot()
    {
        if (TrendPlot?.Plot is null)
            return;

        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        TrendPlot.Plot.Axes.DateTimeTicksBottom();
        TrendPlot.Plot.Title(isEn ? "Live Modbus Telemetry Trend" : "Canlı Modbus Trend Grafiği");
        TrendPlot.Plot.YLabel(isEn ? "Scaled Value" : "Ölçekli Değer");
        TrendPlot.Plot.ShowLegend();
    }

    private void OnTrendPointAdded(string registerId, string legendLabel, DateTime timestamp, double value)
    {
        if (TrendPlot?.Plot is null)
            return;

        if (!_series.TryGetValue(registerId, out var entry))
        {
            var xs = new List<double>();
            var ys = new List<double>();
            Scatter scatter = TrendPlot.Plot.Add.Scatter(xs, ys);
            scatter.LegendText = legendLabel;
            scatter.LineWidth = 2;
            scatter.MarkerSize = 4;
            entry = (xs, ys, scatter);
            _series[registerId] = entry;
        }

        entry.Xs.Add(timestamp.ToOADate());
        entry.Ys.Add(value);

        if (entry.Xs.Count > 500)
        {
            entry.Xs.RemoveAt(0);
            entry.Ys.RemoveAt(0);
        }

        TrendPlot.Plot.Axes.AutoScale();
        TrendPlot.Refresh();
    }

    private void OnTrendCleared()
    {
        _series.Clear();
        if (TrendPlot?.Plot is null)
            return;

        TrendPlot.Plot.Clear();
        ConfigurePlot();
        TrendPlot.Refresh();
    }

    private async void OpenProfile_Click(object sender, RoutedEventArgs e)
    {
        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        var dialog = new OpenFileDialog
        {
            Title = isEn ? "Open Device Profile" : "Cihaz Profili Aç",
            Filter = isEn
                ? "Profile Files (*.json;*.yaml;*.yml;*.csv)|*.json;*.yaml;*.yml;*.csv"
                : "Profil Dosyaları (*.json;*.yaml;*.yml;*.csv)|*.json;*.yaml;*.yml;*.csv"
        };

        if (dialog.ShowDialog(this) == true)
            await _viewModel.LoadProfileFromPathAsync(dialog.FileName);
    }

    private async void SaveProfile_Click(object sender, RoutedEventArgs e)
    {
        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        var dialog = new SaveFileDialog
        {
            Title = isEn ? "Save Device Profile" : "Cihaz Profilini Kaydet",
            Filter = "JSON (*.json)|*.json|YAML (*.yaml)|*.yaml|CSV (*.csv)|*.csv",
            FileName = "device_profile.json"
        };

        if (dialog.ShowDialog(this) == true)
        {
            await _viewModel.SaveActiveProfileAsync(dialog.FileName);
            _viewModel.RefreshProfileCatalogCommand.Execute(null);
        }
    }

    private void OpenImportWizard_Click(object sender, RoutedEventArgs e)
    {
        var wizard = new ImportWizardWindow(_viewModel.CreateImportWizardViewModel())
        {
            Owner = this
        };

        if (wizard.ShowDialog() == true && wizard.ViewModel.ResultingProfile is not null)
        {
            _viewModel.ApplyProfile(wizard.ViewModel.ResultingProfile);
        }
    }

    private async void ExportSniffer_Click(object sender, RoutedEventArgs e)
    {
        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        var dialog = new SaveFileDialog
        {
            Title = isEn ? "Export Hex Sniffer Log" : "Hex Sniffer Kayıtlarını Dışa Aktar",
            Filter = isEn
                ? "CSV File (*.csv)|*.csv|Text File (*.txt)|*.txt"
                : "CSV Dosyası (*.csv)|*.csv|Metin Dosyası (*.txt)|*.txt",
            FileName = $"modbus_sniffer_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };

        if (dialog.ShowDialog(this) == true)
            await _viewModel.ExportSnifferAsync(dialog.FileName);
    }

    private async void ExportRs232_Click(object sender, RoutedEventArgs e)
    {
        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        var dialog = new SaveFileDialog
        {
            Title = isEn ? "Export RS-232 Terminal Log" : "RS-232 Terminal Kayıtlarını Dışa Aktar",
            Filter = isEn
                ? "CSV File (*.csv)|*.csv|Text File (*.txt)|*.txt"
                : "CSV Dosyası (*.csv)|*.csv|Metin Dosyası (*.txt)|*.txt",
            FileName = $"rs232_terminal_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };

        if (dialog.ShowDialog(this) == true)
            await _viewModel.ExportRs232FramesAsync(dialog.FileName);
    }

    // ==================== THEME (LIGHT/DARK), LANGUAGE (TR/EN), TOPMOST, HELP (GCODE2PLC STYLE) ====================
    private void LoadSavedPreferences()
    {
        string baseDir = MainViewModel.AppRootDirectory;
        bool isDark = true;
        string lang = "tr";
        bool topmost = false;

        try
        {
            string tf = Path.Combine(baseDir, "selected_theme.txt");
            if (File.Exists(tf))
                isDark = !string.Equals(File.ReadAllText(tf).Trim(), "light", StringComparison.OrdinalIgnoreCase);

            string lf = Path.Combine(baseDir, "selected_language.txt");
            if (File.Exists(lf))
                lang = File.ReadAllText(lf).Trim();

            string topf = Path.Combine(baseDir, "selected_topmost.txt");
            if (File.Exists(topf))
                topmost = string.Equals(File.ReadAllText(topf).Trim(), "true", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
        }

        Topmost = topmost;
        UpdateTopmostButton();
        ApplyTheme(isDark, saveToDisk: false);

        _suppressLanguageChange = true;
        try
        {
            if (CmbLanguage != null)
                CmbLanguage.SelectedIndex = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        }
        finally
        {
            _suppressLanguageChange = false;
        }

        ApplyLanguage(lang, saveToDisk: false);
        _viewModel.LoadUserSettings();
    }

    private void BtnThemeLight_Click(object sender, RoutedEventArgs e) => ApplyTheme(isDark: false, saveToDisk: true);
    private void BtnThemeDark_Click(object sender, RoutedEventArgs e) => ApplyTheme(isDark: true, saveToDisk: true);

    private void ApplyTheme(bool isDark, bool saveToDisk)
    {
        _isDarkTheme = isDark;
        if (saveToDisk)
        {
            try
            {
                File.WriteAllText(Path.Combine(MainViewModel.AppRootDirectory, "selected_theme.txt"), isDark ? "dark" : "light", Encoding.UTF8);
            }
            catch
            {
            }
        }

        if (isDark)
        {
            Resources["BgWindow"] = new SolidColorBrush(Color.FromRgb(0x0B, 0x0F, 0x19));
            Resources["BgCard"] = new SolidColorBrush(Color.FromRgb(0x13, 0x1B, 0x2E));
            Resources["BgSubCard"] = new SolidColorBrush(Color.FromRgb(0x0F, 0x17, 0x2A));
            Resources["BorderCard"] = new SolidColorBrush(Color.FromRgb(0x23, 0x30, 0x4E));
            Resources["BorderSub"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B));
            Resources["TextMain"] = new SolidColorBrush(Color.FromRgb(0xF1, 0xF5, 0xF9));
            Resources["TextMuted"] = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8));
            Resources["TextAccent"] = new SolidColorBrush(Color.FromRgb(0x38, 0xBD, 0xF8));

            Resources["DgBg"] = new SolidColorBrush(Color.FromRgb(0x0B, 0x0F, 0x19));
            Resources["DgRowBg"] = new SolidColorBrush(Color.FromRgb(0x0F, 0x17, 0x2A));
            Resources["DgAltRowBg"] = new SolidColorBrush(Color.FromRgb(0x13, 0x1C, 0x31));
            Resources["DgHeaderBg"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B));
            Resources["DgHeaderFg"] = new SolidColorBrush(Color.FromRgb(0x38, 0xBD, 0xF8));
            Resources["DgGridLines"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B));

            Resources["TabBg"] = new SolidColorBrush(Color.FromRgb(0x13, 0x1B, 0x2E));
            Resources["TabHoverBg"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B));
            Resources["TabActiveBg"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x3A, 0x8A));
            Resources["TabActiveFg"] = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
            Resources["TabBorder"] = new SolidColorBrush(Color.FromRgb(0x23, 0x30, 0x4E));
            Resources["TabActiveBorder"] = new SolidColorBrush(Color.FromRgb(0x38, 0xBD, 0xF8));

            Resources["BtnMiniBg"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B));
            Resources["BtnMiniFg"] = new SolidColorBrush(Color.FromRgb(0xF1, 0xF5, 0xF9));
            Resources["BtnMiniBorder"] = new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55));
            Resources["BtnMiniHoverBg"] = new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55));
        }
        else
        {
            Resources["BgWindow"] = new SolidColorBrush(Color.FromRgb(0xEA, 0xEE, 0xF4));
            Resources["BgCard"] = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
            Resources["BgSubCard"] = new SolidColorBrush(Color.FromRgb(0xF8, 0xFA, 0xFC));
            Resources["BorderCard"] = new SolidColorBrush(Color.FromRgb(0xCB, 0xD5, 0xE1));
            Resources["BorderSub"] = new SolidColorBrush(Color.FromRgb(0xCB, 0xD5, 0xE1));
            Resources["TextMain"] = new SolidColorBrush(Color.FromRgb(0x0F, 0x17, 0x2A));
            Resources["TextMuted"] = new SolidColorBrush(Color.FromRgb(0x47, 0x55, 0x69));
            Resources["TextAccent"] = new SolidColorBrush(Color.FromRgb(0x02, 0x84, 0xC7));

            Resources["DgBg"] = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
            Resources["DgRowBg"] = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
            Resources["DgAltRowBg"] = new SolidColorBrush(Color.FromRgb(0xF8, 0xFA, 0xFC));
            Resources["DgHeaderBg"] = new SolidColorBrush(Color.FromRgb(0xE2, 0xE8, 0xF0));
            Resources["DgHeaderFg"] = new SolidColorBrush(Color.FromRgb(0x0F, 0x17, 0x2A));
            Resources["DgGridLines"] = new SolidColorBrush(Color.FromRgb(0xE2, 0xE8, 0xF0));

            Resources["TabBg"] = new SolidColorBrush(Color.FromRgb(0xE2, 0xE8, 0xF0));
            Resources["TabHoverBg"] = new SolidColorBrush(Color.FromRgb(0xCB, 0xD5, 0xE1));
            Resources["TabActiveBg"] = new SolidColorBrush(Color.FromRgb(0x02, 0x84, 0xC7));
            Resources["TabActiveFg"] = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
            Resources["TabBorder"] = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8));
            Resources["TabActiveBorder"] = new SolidColorBrush(Color.FromRgb(0x03, 0x69, 0xA1));

            Resources["BtnMiniBg"] = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
            Resources["BtnMiniFg"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B));
            Resources["BtnMiniBorder"] = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8));
            Resources["BtnMiniHoverBg"] = new SolidColorBrush(Color.FromRgb(0xE0, 0xF2, 0xFE));
        }

        UpdateThemeButtonHighlights();
        UpdateDynamicActionButtons();
        if (_helpWindow is { IsVisible: true })
            _helpWindow.ApplyTheme(isDark);
    }

    private void UpdateThemeButtonHighlights()
    {
        var activeBg = new SolidColorBrush(Color.FromRgb(0x02, 0x84, 0xC7));
        var activeFg = Brushes.White;

        if (BtnThemeDark != null && BtnThemeLight != null)
        {
            if (_isDarkTheme)
            {
                BtnThemeDark.Background = activeBg; BtnThemeDark.Foreground = activeFg;
                BtnThemeLight.ClearValue(BackgroundProperty); BtnThemeLight.ClearValue(ForegroundProperty);
            }
            else
            {
                BtnThemeLight.Background = activeBg; BtnThemeLight.Foreground = activeFg;
                BtnThemeDark.ClearValue(BackgroundProperty); BtnThemeDark.ClearValue(ForegroundProperty);
            }
        }

        if (BtnTopThemeDark != null && BtnTopThemeLight != null)
        {
            if (_isDarkTheme)
            {
                BtnTopThemeDark.Background = activeBg; BtnTopThemeDark.Foreground = activeFg;
                BtnTopThemeLight.ClearValue(BackgroundProperty); BtnTopThemeLight.ClearValue(ForegroundProperty);
            }
            else
            {
                BtnTopThemeLight.Background = activeBg; BtnTopThemeLight.Foreground = activeFg;
                BtnTopThemeDark.ClearValue(BackgroundProperty); BtnTopThemeDark.ClearValue(ForegroundProperty);
            }
        }
    }

    private void BtnToggleTopmost_Click(object sender, RoutedEventArgs e)
    {
        Topmost = !Topmost;
        UpdateTopmostButton();
        try
        {
            File.WriteAllText(Path.Combine(MainViewModel.AppRootDirectory, "selected_topmost.txt"), Topmost ? "true" : "false", Encoding.UTF8);
        }
        catch
        {
        }
    }

    private void UpdateTopmostButton()
    {
        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        var activeBg = new SolidColorBrush(Color.FromRgb(0x05, 0x96, 0x69));

        if (BtnToggleTopmost != null)
        {
            BtnToggleTopmost.Content = Topmost
                ? (isEn ? "📌 On Top ✓" : "📌 Üstte ✓")
                : (isEn ? "📌 On Top" : "📌 Üstte");
            if (Topmost) { BtnToggleTopmost.Background = activeBg; BtnToggleTopmost.Foreground = Brushes.White; }
            else { BtnToggleTopmost.ClearValue(BackgroundProperty); BtnToggleTopmost.ClearValue(ForegroundProperty); }
        }

        if (BtnTopTopmost != null)
        {
            BtnTopTopmost.Content = Topmost ? "📌✓" : "📌";
            if (Topmost) { BtnTopTopmost.Background = activeBg; BtnTopTopmost.Foreground = Brushes.White; }
            else { BtnTopTopmost.ClearValue(BackgroundProperty); BtnTopTopmost.ClearValue(ForegroundProperty); }
        }
    }

    private void BtnToggleLanguage_Click(object sender, RoutedEventArgs e)
    {
        string nextLang = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase) ? "tr" : "en";
        SyncLanguageSelection(nextLang);
    }

    private void CmbLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressLanguageChange) return;
        if (CmbLanguage?.SelectedItem is ComboBoxItem item)
        {
            string? tag = item.Tag as string;
            string lang = !string.IsNullOrEmpty(tag) ? tag : (item.Content?.ToString()?.Contains("English") == true ? "en" : "tr");
            ApplyLanguage(lang, saveToDisk: true);
        }
    }

    private void SyncLanguageSelection(string lang)
    {
        _suppressLanguageChange = true;
        try
        {
            if (CmbLanguage != null)
                CmbLanguage.SelectedIndex = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        }
        finally
        {
            _suppressLanguageChange = false;
        }
        ApplyLanguage(lang, saveToDisk: true);
    }

    private void ApplyLanguage(string lang, bool saveToDisk)
    {
        _currentLanguage = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
        bool isEn = _currentLanguage == "en";

        if (saveToDisk)
        {
            try
            {
                File.WriteAllText(Path.Combine(MainViewModel.AppRootDirectory, "selected_language.txt"), _currentLanguage, Encoding.UTF8);
            }
            catch
            {
            }
        }

        _viewModel.SetLanguage(_currentLanguage);

        Title = isEn
            ? "Modbus RS232 Finder & Tester — Industrial Modbus & RS-232 Client, Diagnostics & Live Monitor | asriakdeniz@gmail.com - www.asriakdeniz.com"
            : "Modbus RS232 Finder & Tester — Endüstriyel Modbus & RS-232 İstemci, Tanılama ve Canlı İzleme | asriakdeniz@gmail.com - www.asriakdeniz.com";

        // Top Bar
        if (BtnTopConnect != null) BtnTopConnect.Content = isEn ? "▶ Connect" : "▶ Bağlan";
        if (BtnTopDisconnect != null) BtnTopDisconnect.Content = isEn ? "⏹ Disconnect" : "⏹ Kes";
        if (BtnTopFindDevice != null) BtnTopFindDevice.Content = isEn ? "🔍 Find Device" : "🔍 Cihaz Bul";
        if (BtnTopRs232Open != null) BtnTopRs232Open.Content = isEn ? "▶ Open Port" : "▶ Portu Aç";
        if (BtnTopRs232Close != null) BtnTopRs232Close.Content = isEn ? "⏹ Close" : "⏹ Kapat";
        if (BtnTopRs232AutoBaud != null) BtnTopRs232AutoBaud.Content = isEn ? "🔍 Auto-Baud" : "🔍 Oto-Baud Bul";
        if (BtnTopRs232Loopback != null) BtnTopRs232Loopback.Content = "🔄 Loopback Test";
        if (LblTopSim != null) LblTopSim.Text = "Sim:";
        if (BtnTopSimConnect != null) BtnTopSimConnect.Content = isEn ? "Connect" : "Bağlan";
        if (BtnTopLang != null) BtnTopLang.Content = isEn ? "EN" : "TR";
        if (BtnBannerAccept != null) BtnBannerAccept.Content = isEn ? "Load Profile" : "Profili Yükle";
        if (BtnBannerDismiss != null) BtnBannerDismiss.Content = isEn ? "Dismiss" : "Kapat";

        // RS-232 Workspace Tabs & Controls
        if (TabRs232Connection != null) TabRs232Connection.Header = isEn ? "🔌 RS-232 Connection & Pins" : "🔌 RS-232 Bağlantı & Pin Kontrol";
        if (TabRs232Terminal != null) TabRs232Terminal.Header = isEn ? "🖥️ RS-232 Free Terminal & Live Data" : "🖥️ RS-232 Serbest Terminal & Canlı Veri";
        if (TabRs232AutoBaud != null) TabRs232AutoBaud.Header = isEn ? "🔍 RS-232 Auto-Baud Finder" : "🔍 RS-232 Otomatik Baud Bulucu";
        if (LblRs232ConnTitle != null) LblRs232ConnTitle.Text = isEn ? "🔌 RS-232 Port & Hardware Pin Settings" : "🔌 RS-232 Port ve Donanım Pin Ayarları";
        if (LblRs232Com != null) LblRs232Com.Text = isEn ? "Serial Port (COM):" : "Seri Port (COM):";
        if (LblRs232Baud != null) LblRs232Baud.Text = isEn ? "Baud Rate:" : "Baud Hızı:";
        if (LblRs232DataBits != null) LblRs232DataBits.Text = isEn ? "Data Bits (8 / 7):" : "Data Bit (8 / 7):";
        if (LblRs232Parity != null) LblRs232Parity.Text = isEn ? "Parity:" : "Eşlik (Parity):";
        if (LblRs232StopBits != null) LblRs232StopBits.Text = isEn ? "Stop Bits:" : "Stop Biti:";
        if (LblRs232Handshake != null) LblRs232Handshake.Text = isEn ? "Flow Control:" : "Akış Kontrolü:";
        if (LblRs232LineEnd != null) LblRs232LineEnd.Text = isEn ? "Line Ending:" : "Satır Sonu (CR/LF):";
        if (LblRs232Checksum != null) LblRs232Checksum.Text = isEn ? "Auto Checksum:" : "Otomatik Checksum:";
        if (LblRs232PinCtrlTitle != null) LblRs232PinCtrlTitle.Text = isEn ? "⚡ Hardware Output Pins (DTR & RTS Power / Handshake)" : "⚡ Donanım Çıkış Pinleri (DTR & RTS Besleme / El Sıkışma)";
        if (BtnRs232Open != null) BtnRs232Open.Content = isEn ? "▶ Open RS-232 Port (Start Listening)" : "▶ RS-232 Portunu Aç (Dinlemeye Başla)";
        if (BtnRs232Close != null) BtnRs232Close.Content = isEn ? "⏹ Close RS-232 Port" : "⏹ RS-232 Portunu Kapat";
        if (BtnRs232GoAutoBaud != null) BtnRs232GoAutoBaud.Content = isEn ? "🔍 Go to RS-232 Auto-Baud Finder Tab" : "🔍 RS-232 Otomatik Baud Bulma Sekmesine Geç";
        if (LblRs232LivePinsTitle != null) LblRs232LivePinsTitle.Text = isEn ? "💡 Live RS-232 Line / Pin Status Indicators (DB9)" : "💡 Canlı RS-232 Hat / Pin Durum Göstergeleri (DB9)";
        if (LblRs232LoopbackTitle != null) LblRs232LoopbackTitle.Text = isEn ? "🔄 RS-232 Cable & USB-Serial Converter Loopback Tester" : "🔄 RS-232 Kablo ve USB-Seri Dönüştürücü Sağlamlık Testi (Loopback)";
        if (LblRs232LoopbackDesc != null) LblRs232LoopbackDesc.Text = isEn
            ? "To verify your USB-RS232 adapter or DB9 cable, short DB9 Pin 2 (RXD) and Pin 3 (TXD) together and click the button below:"
            : "USB-RS232 dönüştürücünüzün veya DB9 uzatma kablonuzun sağlam olup olmadığını test etmek için DB9 ucunda Pin 2 (RXD) ile Pin 3 (TXD) pinlerini bir tel veya cımbızla kısa devre edin ve aşağıdaki butona tıklayın:";
        if (BtnRs232RunLoopback != null) BtnRs232RunLoopback.Content = isEn ? "🔄 Run Loopback Hardware Test (Pin 2 RX ↔ Pin 3 TX)" : "🔄 Loopback Donanım Testini Çalıştır (Pin 2 RX ↔ Pin 3 TX)";
        if (LblRs232PinoutTitle != null) LblRs232PinoutTitle.Text = isEn ? "📌 RS-232 DB9 Pinout & Straight vs Null-Modem Cable Guide" : "📌 RS-232 DB9 Pin Dizilimi ve Düz vs Çapraz (Null-Modem) Kablo Rehberi";
        if (LblRs232CmdInput != null) LblRs232CmdInput.Text = isEn ? "Command / Data:" : "Komut / Veri:";
        if (ChkRs232HexMode != null) ChkRs232HexMode.Content = isEn ? "HEX Mode (e.g. 02 30 31 03)" : "HEX Modu (Örn: 02 30 31 03)";
        if (BtnRs232Send != null) BtnRs232Send.Content = isEn ? "📤 Send" : "📤 Gönder";
        if (ChkRs232AutoSend != null) ChkRs232AutoSend.Content = isEn ? "Auto-Send (ms):" : "Periyodik Gönder (ms):";
        if (BtnRs232StartMonitor != null) BtnRs232StartMonitor.Content = isEn ? "▶ Start" : "▶ Başlat";
        if (BtnRs232StopMonitor != null) BtnRs232StopMonitor.Content = isEn ? "⏹ Stop" : "⏹ Durdur";
        if (BtnRs232Clear != null) BtnRs232Clear.Content = isEn ? "🗑 Clear" : "🗑 Temizle";
        if (LblRs232Presets != null) LblRs232Presets.Text = isEn ? "Quick Commands:" : "Hızlı Komutlar:";
        if (LblRs232LiveValueTitle != null) LblRs232LiveValueTitle.Text = isEn ? "⚖️ Live Extracted Numeric Value (Scale / Sensor)" : "⚖️ Canlı Ayıklanan Sayısal Değer (Terazi / Sensör)";
        if (LblRs232ExtractedCaption != null) LblRs232ExtractedCaption.Text = isEn ? "EXTRACTED MEASUREMENT:" : "AYIKLANAN ÖLÇÜM DEĞERİ:";
        if (LblRs232LastLineCaption != null) LblRs232LastLineCaption.Text = isEn ? "Latest Incoming Raw ASCII Line:" : "Son Gelen Ham ASCII Satırı:";
        if (ChkRs232PlotToTrend != null) ChkRs232PlotToTrend.Content = isEn ? "📈 Forward extracted numeric values to Live Trend Chart" : "📈 Ayıklanan sayısal değerleri Trend Grafiğine aktar";
        if (LblRs232AutoBaudTitle != null) LblRs232AutoBaudTitle.Text = isEn ? "⚙️ RS-232 Auto-Baud Scan Settings" : "⚙️ RS-232 Otomatik Baud Arama Ayarları";
        if (LblRs232ScanMode != null) LblRs232ScanMode.Text = isEn ? "Scan Method:" : "Arama Yöntemi:";
        if (LblRs232ProbeCmd != null) LblRs232ProbeCmd.Text = isEn ? "Probe Command:" : "Sorgu Komutu:";
        if (LblRs232ListenWin != null) LblRs232ListenWin.Text = isEn ? "Listen Window:" : "Dinleme Süresi:";
        if (ChkRs232StopFirst != null) ChkRs232StopFirst.Content = isEn ? "Stop on first high-confidence (80%+) match" : "İlk yüksek uyumlu (%80+) eşleşmede dur";
        if (BtnStartRs232AutoBaud != null) BtnStartRs232AutoBaud.Content = isEn ? "▶ Start RS-232 Baud Scan" : "▶ RS-232 Baud Taramasını Başlat";
        if (BtnCancelRs232AutoBaud != null) BtnCancelRs232AutoBaud.Content = isEn ? "⏹ Stop Scan" : "⏹ Taramayı Durdur";
        if (LblRs232FoundTitle != null) LblRs232FoundTitle.Text = isEn ? "📡 Detected RS-232 Baud & Framing Candidates" : "📡 Algılanan RS-232 Baud ve Çerçeve Sonuçları";

        // Main Workspace Tabs
        if (TabConnection != null) TabConnection.Header = isEn ? "🔌 Connection" : "🔌 Bağlantı";
        if (TabLiveMonitor != null) TabLiveMonitor.Header = isEn ? "📊 Live Monitor & Control" : "📊 Canlı İzleme ve Kontrol";
        if (TabAutoDiscovery != null) TabAutoDiscovery.Header = isEn ? "🔍 Auto Device Finder" : "🔍 Otomatik Cihaz Bulma";
        if (TabDiscoveryScan != null) TabDiscoveryScan.Header = isEn ? "🧭 Discovery & Address Scan" : "🧭 Cihaz Keşfi & Adres Tarama";
        if (TabSniffer != null) TabSniffer.Header = "📡 Hex Sniffer";
        if (TabTrendLog != null) TabTrendLog.Header = isEn ? "📈 Trend & Data Logging" : "📈 Trend ve Veri Kaydı";
        if (TabAlarmsLogs != null) TabAlarmsLogs.Header = isEn ? "🔔 Alarms & System Log" : "🔔 Alarmlar ve Günlük";
        if (TabThemeLangHelp != null) TabThemeLangHelp.Header = isEn ? "🎨 Theme-Lang-Help" : "🎨 Tema-Dil-Yardım";

        // Tab 0: Connection Settings
        if (LblConnCardTitle != null) LblConnCardTitle.Text = isEn ? "🔌 Connection Parameters" : "🔌 Bağlantı Parametreleri";
        if (LblConnProto != null) LblConnProto.Text = isEn ? "Connection Type:" : "Bağlantı Tipi:";
        if (LblConnHost != null) LblConnHost.Text = isEn ? "IP Address / Host:" : "IP Adresi / Host:";
        if (LblConnPort != null) LblConnPort.Text = "TCP Port:";
        if (LblConnCom != null) LblConnCom.Text = isEn ? "Serial Port (COM):" : "Seri Port (COM):";
        if (LblConnBaud != null) LblConnBaud.Text = isEn ? "Baud Rate:" : "Baud Hızı:";
        if (LblConnDataBits != null) LblConnDataBits.Text = isEn ? "Data Bits (8 / 7):" : "Data Bit (8 / 7):";
        if (LblConnParity != null) LblConnParity.Text = isEn ? "Parity:" : "Eşlik (Parity):";
        if (LblConnStopBits != null) LblConnStopBits.Text = isEn ? "Stop Bits:" : "Stop Biti:";
        if (LblConnSlaveId != null) LblConnSlaveId.Text = "Slave / Unit ID:";
        if (LblConnTimeout != null) LblConnTimeout.Text = isEn ? "Timeout:" : "Zaman Aşımı:";
        if (LblConnRetry != null) LblConnRetry.Text = isEn ? "Retry Count:" : "Tekrar Deneme:";
        if (ChkConnAutoReconnect != null) ChkConnAutoReconnect.Content = isEn ? "Automatically reconnect on connection loss" : "Bağlantı koparsa otomatik yeniden bağlan";
        if (BtnConnConnect != null) BtnConnConnect.Content = isEn ? "▶ Connect to Device" : "▶ Cihaza Bağlan";
        if (BtnConnDisconnect != null) BtnConnDisconnect.Content = isEn ? "⏹ Disconnect" : "⏹ Bağlantıyı Kes";
        if (BtnConnFindDevice != null) BtnConnFindDevice.Content = isEn ? "🔍 Go to Auto Device Finder Tab" : "🔍 Otomatik Cihaz Bulma Sekmesine Geç";
        if (LblConnGuideTitle != null) LblConnGuideTitle.Text = isEn ? "📋 Device Profile & RS-485 Wiring Guide" : "📋 Cihaz Profili & RS-485 Bağlantı Kılavuzu";
        if (LblConnProfileSelect != null) LblConnProfileSelect.Text = isEn ? "Active Device Profile:" : "Aktif Cihaz Profili:";

        // Tab 1: Live Monitor
        if (LblProfileSelect != null) LblProfileSelect.Text = isEn ? "📋 Device Profile:" : "📋 Cihaz Profili:";
        if (BtnOpenProfile != null) BtnOpenProfile.Content = isEn ? "📂 Open" : "📂 Aç";
        if (BtnSaveProfile != null) BtnSaveProfile.Content = isEn ? "💾 Save" : "💾 Kaydet";
        if (BtnImportCsvExcel != null) BtnImportCsvExcel.Content = "📊 CSV/Excel";
        if (ChkOneBased != null) ChkOneBased.Content = isEn ? "1-Based (40001)" : "1-Tabanlı (40001)";
        if (LblPollPeriod != null) LblPollPeriod.Text = isEn ? "Interval(ms):" : "Periyot(ms):";
        if (BtnPollOnce != null) BtnPollOnce.Content = isEn ? "▶ Read Once" : "▶ Tek Sefer Oku";

        if (LblSearchReg != null) LblSearchReg.Text = isEn ? "🔍 Search:" : "🔍 Ara:";
        if (ChkPollOnlyFiltered != null) ChkPollOnlyFiltered.Content = isEn ? "Poll Filtered Only" : "Sadece Filtreyi Oku";
        if (LblManualOp != null) LblManualOp.Text = isEn ? "Single Op:" : "Tekil İşlem:";
        if (LblManualAddr != null) LblManualAddr.Text = isEn ? "Addr:" : "Adr:";
        if (LblManualCount != null) LblManualCount.Text = isEn ? "Qty:" : "Adet:";
        if (LblManualVal != null) LblManualVal.Text = isEn ? "Val:" : "Değer:";
        if (BtnManualExec != null) BtnManualExec.Content = isEn ? "Execute" : "Çalıştır";

        if (ColRegName != null) ColRegName.Header = isEn ? "Parameter Name" : "Parametre Adı";
        if (ColRegAddr != null) ColRegAddr.Header = isEn ? "Address" : "Adres";
        if (ColRegType != null) ColRegType.Header = isEn ? "Type" : "Tip";
        if (ColRegAccess != null) ColRegAccess.Header = isEn ? "Access" : "Erişim";
        if (ColRegVal != null) ColRegVal.Header = isEn ? "Value" : "Değer";
        if (ColRegUnit != null) ColRegUnit.Header = isEn ? "Unit" : "Birim";
        if (ColRegWrite != null) ColRegWrite.Header = isEn ? "Write Value" : "Değer Yaz";
        if (ColRegRaw != null) ColRegRaw.Header = isEn ? "Raw (Hex)" : "Ham (Hex)";
        if (ColRegBit != null) ColRegBit.Header = isEn ? "Bit / Status" : "Bit / Durum";

        if (LblSelectedParamTitle != null) LblSelectedParamTitle.Text = isEn ? "📌 Selected Parameter Details" : "📌 Seçili Parametre Detayı";
        if (LblReadValue != null) LblReadValue.Text = isEn ? "Current Value:" : "Okunan Değer:";
        if (LblQuickWrite != null) LblQuickWrite.Text = isEn ? "Write:" : "Değer Yaz:";
        if (BtnDetailSendWrite != null) BtnDetailSendWrite.Content = isEn ? "Send" : "Gönder";
        if (ExpWiringGuide != null) ExpWiringGuide.Header = isEn ? "🔌 Device Wiring & RS-485 Guide" : "🔌 Cihaz Bağlantı & RS-485 Özeti";
        if (LblInspectorTitle != null) LblInspectorTitle.Text = isEn ? "🔬 Multi-Type Live Inspector" : "🔬 Çoklu Veri Tipi Çözümleyici";
        if (BtnRead4Reg != null) BtnRead4Reg.Content = isEn ? "Read 4 Regs" : "4 Reg Oku";

        // Tab 2: Auto Device Discovery
        if (LblDiscSettingsTitle != null) LblDiscSettingsTitle.Text = isEn ? "⚙️ Scan Parameters" : "⚙️ Tarama Parametreleri";
        if (LblDiscMode != null) LblDiscMode.Text = isEn ? "Scan Type:" : "Tarama Türü:";
        if (LblDiscSerialProto != null) LblDiscSerialProto.Text = isEn ? "Protocol:" : "Seri Protokol:";
        if (LblDiscBauds != null) LblDiscBauds.Text = isEn ? "Baud Rates:" : "Baud Hızları:";
        if (BtnDiscBaudAll != null) BtnDiscBaudAll.Content = isEn ? "All" : "Tümü";
        if (BtnDiscBaudCommon != null) BtnDiscBaudCommon.Content = isEn ? "Common" : "Yaygın";
        if (LblDiscFraming != null) LblDiscFraming.Text = isEn ? "Framing Options:" : "Çerçeve Seçenekleri:";
        if (BtnDiscFrameAll != null) BtnDiscFrameAll.Content = isEn ? "All" : "Tümü";
        if (BtnDiscFrameStd != null) BtnDiscFrameStd.Content = isEn ? "Standard" : "Standart";
        if (LblDiscDataBits != null) LblDiscDataBits.Text = "Data Bit:";
        if (LblDiscParity != null) LblDiscParity.Text = isEn ? "Parity:" : "Eşlik:";
        if (LblDiscStopBits != null) LblDiscStopBits.Text = "Stop Bit:";
        if (LblDiscStartIp != null) LblDiscStartIp.Text = isEn ? "Start IP:" : "Başlangıç IP:";
        if (LblDiscEndIp != null) LblDiscEndIp.Text = isEn ? "End IP:" : "Bitiş IP:";
        if (LblDiscQuickIp != null) LblDiscQuickIp.Text = isEn ? "Quick IP:" : "Hızlı IP Seçimi:";
        if (BtnLocalSubnet != null) BtnLocalSubnet.Content = isEn ? "Local Subnet" : "Yerel Alt Ağ";
        if (LblDiscPorts != null) LblDiscPorts.Text = isEn ? "TCP Ports:" : "TCP Portları:";
        if (LblDiscTcpProto != null) LblDiscTcpProto.Text = isEn ? "Protocol:" : "Ağ Protokolü:";
        if (LblDiscSlaveRange != null) LblDiscSlaveRange.Text = isEn ? "Slave ID Range:" : "Slave ID Aralığı:";
        if (LblDiscProbeAddr != null) LblDiscProbeAddr.Text = isEn ? "Probe Address:" : "Test Adresi:";
        if (LblDiscTimeout != null) LblDiscTimeout.Text = isEn ? "Timeout:" : "Zaman Aşımı:";
        if (ChkStopOnFirst != null) ChkStopOnFirst.Content = isEn ? "Stop on first discovered device" : "İlk bulunan cihazda taramayı durdur";
        if (BtnStartDiscovery != null) BtnStartDiscovery.Content = isEn ? "▶ Start Scan" : "▶ Taramayı Başlat";
        if (BtnCancelDiscovery != null) BtnCancelDiscovery.Content = isEn ? "⏹ Stop Scan" : "⏹ Taramayı Durdur";
        if (LblFoundDevicesTitle != null) LblFoundDevicesTitle.Text = isEn ? "📡 Discovered Devices" : "📡 Bulunan Cihazlar";
        if (ColDiscEndpoint != null) ColDiscEndpoint.Header = isEn ? "Endpoint" : "Uç Nokta";
        if (ColDiscParams != null) ColDiscParams.Header = isEn ? "Parameters" : "Parametreler";
        if (ColDiscResp != null) ColDiscResp.Header = isEn ? "Device Response" : "Cihaz Yanıtı";
        if (ColDiscIdentity != null) ColDiscIdentity.Header = isEn ? "Identity (FC43)" : "Kimlik (FC43)";
        if (ColDiscAction != null) ColDiscAction.Header = isEn ? "Action" : "İşlem";

        // Tab 3: Discovery & Scan
        if (LblFc43Title != null) LblFc43Title.Text = isEn ? "FC 43 / 14 Device Identity" : "FC 43 / 14 Cihaz Kimliği";
        if (LblFc43Desc != null) LblFc43Desc.Text = isEn
            ? "Queries MEI (0x2B/0x0E) identity and falls back to device register signature probe:"
            : "MEI (0x2B/0x0E) kimlik sorgusu ve otomatik cihaz imza testi:";
        if (BtnReadFc43 != null) BtnReadFc43.Content = isEn ? "Read Device Identity" : "Cihaz Kimliğini Oku";
        if (ColFc43Key != null) ColFc43Key.Header = isEn ? "Field" : "Alan";
        if (ColFc43Val != null) ColFc43Val.Header = isEn ? "Value" : "Değer";
        if (LblSunSpecTitle != null) LblSunSpecTitle.Text = isEn ? "SunSpec Model Scanner ('SunS')" : "SunSpec Model Tarayıcı ('SunS')";
        if (LblSunSpecDesc != null) LblSunSpecDesc.Text = isEn
            ? "For Solar PV Inverters & SunSpec Energy Meters (scans 'SunS' model chain at 40000/50000/0):"
            : "Solar PV İnverter ve SunSpec uyumlu Enerji Analizörlerinde 40000/50000/0 adresindeki 'SunS' model zincirini çözer:";
        if (LblSunSpecBase != null) LblSunSpecBase.Text = isEn ? "Base Addr:" : "Taban Adres:";
        if (BtnScanSunSpec != null) BtnScanSunSpec.Content = isEn ? "Scan SunSpec" : "SunSpec Tara";
        if (LblAutoScanTitle != null) LblAutoScanTitle.Text = isEn ? "Register Address Scanner (Auto-Scan)" : "Register Adres Tarayıcı (Auto-Scan)";
        if (LblScanStart != null) LblScanStart.Text = isEn ? "From:" : "Baş:";
        if (LblScanEnd != null) LblScanEnd.Text = isEn ? "To:" : "Bit:";
        if (BtnStartAutoScan != null) BtnStartAutoScan.Content = isEn ? "▶ Scan" : "▶ Tara";
        if (BtnCancelAutoScan != null) BtnCancelAutoScan.Content = isEn ? "⏹ Stop" : "⏹ Durdur";
        if (ColScanAddr != null) ColScanAddr.Header = isEn ? "Address" : "Adres";
        if (ColScanStatus != null) ColScanStatus.Header = isEn ? "Status" : "Durum";
        if (ColScanDetail != null) ColScanDetail.Header = isEn ? "Detail / Value" : "Detay / Değer";

        // Tab 4: Hex Sniffer
        if (LblSnifferDir != null) LblSnifferDir.Text = isEn ? "Direction:" : "Yön:";
        if (LblSnifferSearch != null) LblSnifferSearch.Text = isEn ? "Search Frame:" : "Paket Ara:";
        if (TglSnifferPause != null) TglSnifferPause.Content = isEn ? "⏸ Pause" : "⏸ Duraklat";
        if (BtnSnifferClear != null) BtnSnifferClear.Content = isEn ? "🗑 Clear" : "🗑 Temizle";
        if (BtnSnifferExport != null) BtnSnifferExport.Content = isEn ? "💾 Export (CSV/TXT)" : "💾 Dışa Aktar (CSV/TXT)";
        if (ColSniffTime != null) ColSniffTime.Header = isEn ? "Timestamp" : "Zaman";
        if (ColSniffDir != null) ColSniffDir.Header = isEn ? "Dir" : "Yön";
        if (ColSniffProto != null) ColSniffProto.Header = isEn ? "Transport" : "Protokol";
        if (ColSniffHeader != null) ColSniffHeader.Header = isEn ? "Header" : "Başlık";
        if (ColSniffRaw != null) ColSniffRaw.Header = isEn ? "Full Raw Hex" : "Tam Ham Hex";
        if (ColSniffSummary != null) ColSniffSummary.Header = isEn ? "Summary" : "Özet";

        // Tab 5: Trend & Logging
        if (BtnClearTrend != null) BtnClearTrend.Content = isEn ? "🗑 Clear Chart" : "🗑 Grafiği Temizle";
        if (TrendPlot?.Plot is not null)
        {
            ConfigurePlot();
            TrendPlot.Refresh();
        }

        // Tab 6: Alarms & System Logs
        if (LblAlarmHistoryTitle != null) LblAlarmHistoryTitle.Text = isEn ? "Alarm History" : "Alarm Geçmişi";
        if (BtnClearAlarms != null) BtnClearAlarms.Content = isEn ? "🗑 Clear" : "🗑 Temizle";
        if (ColAlarmTime != null) ColAlarmTime.Header = isEn ? "Timestamp" : "Zaman";
        if (ColAlarmTag != null) ColAlarmTag.Header = isEn ? "Parameter" : "Etiket";
        if (ColAlarmVal != null) ColAlarmVal.Header = isEn ? "Value" : "Değer";
        if (ColAlarmState != null) ColAlarmState.Header = isEn ? "State" : "Durum";
        if (ColAlarmMsg != null) ColAlarmMsg.Header = isEn ? "Message" : "Mesaj";
        if (LblSystemLogTitle != null) LblSystemLogTitle.Text = isEn ? "System & Communication Log" : "Sistem ve İletişim Günlüğü";

        // Tab 7: Theme-Lang-Help
        if (LblThemeSectionTitle != null) LblThemeSectionTitle.Text = isEn ? "🎨 Appearance, Theme & Window Behavior" : "🎨 Görünüm, Tema & Pencere Davranışı";
        if (LblAppearance != null) LblAppearance.Text = isEn ? "Appearance & Theme:" : "Görünüm & Tema:";
        if (BtnThemeLight != null) BtnThemeLight.Content = isEn ? "☀️ Light" : "☀️ Açık";
        if (BtnThemeDark != null) BtnThemeDark.Content = isEn ? "🌙 Dark" : "🌙 Koyu";
        if (BtnHeaderHelp != null) BtnHeaderHelp.Content = isEn ? "? Help Guide" : "? Yardım";
        if (LblLanguage != null) LblLanguage.Text = isEn ? "Interface Language:" : "Arayüz Dili:";
        if (BtnOpenRichHelp != null) BtnOpenRichHelp.Content = isEn ? "📖 Open Detailed Help Window (TR / EN)" : "📖 Detaylı Yardım Penceresini Aç (TR / EN)";
        if (LblHelpGuideTitle != null) LblHelpGuideTitle.Text = isEn
            ? "📘 Modbus RS232 Finder & Tester — Quick Guide, Modbus & RS-232 Reference Manual"
            : "📘 Modbus RS232 Finder & Tester — Hızlı Yardım, Modbus & RS-232 Kılavuzu";

        if (TxtHelpGuideBody != null)
        {
            TxtHelpGuideBody.Text = isEn
                ? "1. INTERPRETING MODBUS ADDRESSES (MODICON 1-BASED vs 0-BASED PROTOCOL vs HEX):\n" +
                  "   • On the wire (inside the Modbus PDU), addresses are ALWAYS 0-based (0x0000..0xFFFF / 0..65535).\n" +
                  "   • Coils (Output Bits, R/W)     : Modicon 00001..09999 -> FC 01 / 05 / 15 -> Wire Address = Address - 1     (e.g. 00001 -> 0)\n" +
                  "   • Discrete Inputs (RO Bits)    : Modicon 10001..19999 -> FC 02           -> Wire Address = Address - 10001 (e.g. 10001 -> 0)\n" +
                  "   • Input Registers (16-Bit RO)  : Modicon 30001..39999 -> FC 04           -> Wire Address = Address - 30001 (e.g. 30001 -> 0, 31001 -> 1000)\n" +
                  "   • Holding Registers (16-Bit)   : Modicon 40001..49999 -> FC 03 / 06 / 16 -> Wire Address = Address - 40001 (e.g. 40001 -> 0, 40101 -> 100)\n" +
                  "   • Hexadecimal Addresses (0xXXXX): Hex addresses in manuals (e.g. Omron 0x2000, Autonics 0x03E8) are already 0-based (do NOT subtract 40001!).\n\n" +
                  "2. 32-BIT BYTE / WORD ORDER (ENDIANNESS ACROSS 2 REGISTERS: Reg[N] & Reg[N+1]):\n" +
                  "   • ABCD (Big-Endian / Standard) : Reg[N] = High Word (HI), Reg[N+1] = Low Word (LO) -> 65536 * Reg[N] + Reg[N+1] (Omron, STAUFF, Siemens, Autonics)\n" +
                  "   • CDAB (Word-Swapped)          : Reg[N] = Low Word (LO), Reg[N+1] = High Word (HI) -> 65536 * Reg[N+1] + Reg[N] (Carel uChiller, Schneider)\n" +
                  "   • BADC / DCBA                  : Byte-swapped / Little-Endian modes (decode all 13 formats simultaneously in '🔬 Multi-Type Live Inspector').\n\n" +
                  "3. RS-232 / SERIAL TEST WORKSPACE (TOP-LEFT '🖥️ RS-232 / SERIAL' ORANGE MODE):\n" +
                  "   • Isolated Dual Workspace      : Switch between '🟢 ⚡ RS-485 / MODBUS' (Blue) and '🟢 🖥️ RS-232 / SERIAL' (Orange) in the top bar without mixing connections.\n" +
                  "   • DB9 Pinout & Null-Modem      : Pin 2=RXD (In), Pin 3=TXD (Out), Pin 5=GND, Pin 4=DTR (+12V Out), Pin 7=RTS (+12V Out), Pin 6=DSR (In), Pin 8=CTS (In), Pin 1=CD (In). For PC <-> Scale/PLC (DTE-to-DTE), use a Null-Modem cable (cross Pin 2 <-> Pin 3, straight Pin 5 <-> Pin 5).\n" +
                  "   • Hardware Pin Control & LEDs  : Toggle DTR/RTS (+12V) live for port-powered converters; monitor CTS, DSR, CD input pins via real-time LEDs.\n" +
                  "   • Loopback Hardware Tester     : Short DB9 Pin 2 (RXD) & Pin 3 (TXD) together and run '🔄 Loopback Test' to verify USB-RS232 converters and cables.\n" +
                  "   • Free Terminal & Value Extract: Start ('▶ Start' Green) / Stop ('⏹ Stop' Red) live streaming, send ASCII or HEX commands with CR/LF/STX-ETX and auto checksums (CRC-16, LRC, XOR BCC, Sum8), and auto-extract numeric measurements (e.g. '24.50 kg') directly to the Trend Chart.\n" +
                  "   • RS-232 Auto-Baud Finder      : Select 'All (Try Passive Listening First, Then Active Query)' to automatically detect Baud rate, Data bits (8/7), Parity, and Stop bits.\n\n" +
                  "4. COMMON MODBUS EXCEPTION CODES & CONTACT:\n" +
                  "   • 01 Illegal Function | 02 Illegal Address | 03 Illegal Value | Timeout (use '🔍 Auto Device Finder')\n" +
                  "   • Developer & Contact : asriakdeniz@gmail.com - www.asriakdeniz.com"
                : "1. MODBUS ADRESLERİNİ YORUMLAMA (MODICON 1-TABANLI vs 0-TABANLI PROTOKOL vs HEX):\n" +
                  "   • Kablo üzerinde (Modbus PDU paketinde) gönderilen adres HER ZAMAN 0-tabanlıdır (0x0000..0xFFFF / 0..65535).\n" +
                  "   • Coils (Çıkış Bitleri, R/W)   : Modicon 00001..09999 -> FC 01 / 05 / 15 -> Protokol Adresi = Adres - 1     (Örn: 00001 -> 0)\n" +
                  "   • Discrete Inputs (Giriş, RO)  : Modicon 10001..19999 -> FC 02           -> Protokol Adresi = Adres - 10001 (Örn: 10001 -> 0)\n" +
                  "   • Input Registers (16-Bit RO)  : Modicon 30001..39999 -> FC 04           -> Protokol Adresi = Adres - 30001 (Örn: 30001 -> 0, 31001 -> 1000)\n" +
                  "   • Holding Registers (16-Bit)   : Modicon 40001..49999 -> FC 03 / 06 / 16 -> Protokol Adresi = Adres - 40001 (Örn: 40001 -> 0, 40101 -> 100)\n" +
                  "   • Hexadecimal Adresler (0xXXXX): Kılavuzda Hex verilen adresler (örn. Omron 0x2000, Autonics 0x03E8) doğrudan 0-tabanlıdır (40001 çıkarılmaz!).\n\n" +
                  "2. 32-BİT BAYT / KELİME SIRALAMASI (ENDIANNESS — 2 REGISTER: Reg[N] ve Reg[N+1]):\n" +
                  "   • ABCD (Big-Endian / Standart) : Reg[N] = Üst Kelime (HI), Reg[N+1] = Alt Kelime (LO) -> 65536 * Reg[N] + Reg[N+1] (Omron, STAUFF, Siemens, Autonics)\n" +
                  "   • CDAB (Word-Swapped)          : Reg[N] = Alt Kelime (LO), Reg[N+1] = Üst Kelime (HI) -> 65536 * Reg[N+1] + Reg[N] (Carel uChiller, Schneider)\n" +
                  "   • BADC / DCBA                  : Bayt/kelime ters sıralamalar (Sağ paneldeki '🔬 Çoklu Veri Tipi Çözümleyici' 13 formatı aynı anda çözer).\n\n" +
                  "3. RS-232 / SERİ TEST MODU (SOL ÜSTTEKİ TURUNCU '🖥️ RS-232 / SERİ TEST' ÇALIŞMA ALANI):\n" +
                  "   • İzole Çift Çalışma Alanı     : Sol üstteki '🟢 ⚡ RS-485 / MODBUS' (Mavi) ve '🟢 🖥️ RS-232 / SERİ TEST' (Turuncu) butonlarıyla iki mod birbirine karışmadan geçiş yapılır.\n" +
                  "   • DB9 Pin Dizilimi & Null-Modem: Pin 2=RXD (Veri Alma), Pin 3=TXD (Gönderme), Pin 5=GND (Toprak), Pin 4=DTR (+12V Çıkış), Pin 7=RTS (+12V Çıkış), Pin 6=DSR (Giriş), Pin 8=CTS (Giriş), Pin 1=CD (Giriş). PC ile Terazi/PLC/Sensör arasında Çapraz (Null-Modem: Pin 2 <-> Pin 3 çapraz, Pin 5 <-> Pin 5 düz) kablo kullanılır.\n" +
                  "   • Donanım Pin Kontrolü & LED'ler: Porttan beslenen dönüştürücüler için DTR/RTS (+12V) pinlerini canlı açıp kapatabilir, CTS/DSR/CD girişlerini canlı LED olarak izleyebilirsiniz.\n" +
                  "   • Loopback Donanım Testi       : DB9 soketinde Pin 2 (RXD) ile Pin 3 (TXD)'ü kısa devre edip '🔄 Loopback Test' butonuyla USB-RS232 dönüştürücü ve kablo sağlamlığını doğrulayın.\n" +
                  "   • Serbest Terminal & Değer Ayıklama: Yeşil '▶ Başlat' / Kırmızı '⏹ Durdur' ile canlı veri akışını yönetin; ASCII veya HEX komutlara otomatik CR/LF/STX-ETX ve Checksum (CRC-16, LRC, XOR BCC, Sum8) ekleyin; terazilerden gelen ('ST,GS,+0024.50 kg') sayısal değerleri otomatik ayıklayıp Trend Grafiğine aktarın.\n" +
                  "   • RS-232 Otomatik Baud Bulucu  : 'Hepsi (Önce Pasif Dinleme, Yanıt Yoksa Aktif Sorgu)' yöntemiyle cihazın Baud hızı, Data Biti (8/7), Parity ve Stop bitini otomatik bulun.\n\n" +
                  "4. MODBUS İSTİSNA KODLARI & İLETİŞİM:\n" +
                  "   • 01 Geçersiz Fonksiyon | 02 Geçersiz Adres | 03 Geçersiz Değer | Timeout ('🔍 Cihaz Bul' ile tarayın)\n" +
                  "   • Geliştirici & İletişim: asriakdeniz@gmail.com - www.asriakdeniz.com";
        }

        UpdateTopmostButton();
        UpdateDynamicActionButtons();
        if (_helpWindow is { IsVisible: true })
            _helpWindow.SetLanguage(_currentLanguage, notifyParent: false);
    }

    private void BtnHeaderHelp_Click(object sender, RoutedEventArgs e)
    {
        if (_helpWindow is { IsVisible: true })
        {
            _helpWindow.ApplyTheme(_isDarkTheme);
            _helpWindow.SetLanguage(_currentLanguage, notifyParent: false);
            _helpWindow.Activate();
            return;
        }

        _helpWindow = new HelpWindow(_currentLanguage, _isDarkTheme)
        {
            Owner = this
        };
        _helpWindow.LanguageChanged += lang => SyncLanguageSelection(lang);
        _helpWindow.Closed += (_, _) => _helpWindow = null;
        _helpWindow.Show();
    }
}
