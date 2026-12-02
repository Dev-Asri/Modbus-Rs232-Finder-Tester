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

    private async void SaveBuilderProfileAs_Click(object sender, RoutedEventArgs e)
    {
        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        string suggested = string.IsNullOrWhiteSpace(_viewModel.BuilderProfileId)
            ? "custom_device.json"
            : $"{_viewModel.BuilderProfileId}.json";

        var dialog = new SaveFileDialog
        {
            Title = isEn ? "Save Custom Device Profile As" : "Oluşturulan Cihaz Profilini Farklı Kaydet",
            Filter = "JSON (*.json)|*.json|YAML (*.yaml)|*.yaml|CSV (*.csv)|*.csv",
            FileName = suggested
        };

        if (dialog.ShowDialog(this) == true)
        {
            await _viewModel.SaveBuilderProfileToCustomPathAsync(dialog.FileName);
        }
    }

    private async void SaveBackupSelectedAs_Click(object sender, RoutedEventArgs e)
    {
        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        string suggested = string.IsNullOrWhiteSpace(_viewModel.BackupName)
            ? $"device_backup_{DateTime.Now:yyyyMMdd_HHmm}.backup.json"
            : $"{_viewModel.BackupName.Trim()}.backup.json";

        var dialog = new SaveFileDialog
        {
            Title = isEn ? "Save Device Backup File As" : "Cihaz Yedek Dosyasını Farklı Kaydet",
            Filter = isEn ? "Backup JSON (*.json)|*.json" : "Yedek Dosyası JSON (*.json)|*.json",
            FileName = suggested
        };

        if (dialog.ShowDialog(this) == true)
        {
            await _viewModel.SaveBackupToCustomPathAsync(dialog.FileName, selectedOnly: true);
        }
    }

    private async void OpenBackupFile_Click(object sender, RoutedEventArgs e)
    {
        bool isEn = string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase);
        var dialog = new OpenFileDialog
        {
            Title = isEn ? "Open Device Backup File for Restore" : "Geri Yüklemek İçin Yedek Dosyası Seç",
            Filter = isEn ? "Backup JSON (*.json)|*.json" : "Yedek Dosyası JSON (*.json)|*.json"
        };

        if (dialog.ShowDialog(this) == true)
        {
            await _viewModel.LoadBackupFromPathAsync(dialog.FileName);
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
        if (TabProfileBuilder != null) TabProfileBuilder.Header = isEn ? "🛠️ Profile Builder" : "🛠️ Profil Oluşturucu";
        if (TabBackupRestore != null) TabBackupRestore.Header = isEn ? "💾 Backup / Restore" : "💾 Backup / Restore";
        if (TabThemeLangHelp != null) TabThemeLangHelp.Header = isEn ? "🎨 Theme-Lang-Help" : "🎨 Tema-Dil-Yardım";
        if (BtnGoProfileBuilder != null) BtnGoProfileBuilder.Content = isEn ? "🛠️ Create Profile" : "🛠️ Profil Oluştur";
        if (BtnLiveBackupRestore != null) BtnLiveBackupRestore.Content = isEn ? "💾 Backup / Restore" : "💾 Backup / Restore";
        if (BtnDiscoveryBackup != null) BtnDiscoveryBackup.Content = isEn ? "💾 Backup / Restore" : "💾 Backup (Yedekle / Geri Yükle)";

        // Tab 8: Backup / Restore
        if (LblBackupSrcTitle != null) LblBackupSrcTitle.Text = isEn ? "📥 1. Load Data Source for Backup" : "📥 1. Yedeklenecek Veri Kaynağını Yükle";
        if (BtnBackupLoadLive != null) BtnBackupLoadLive.Content = isEn ? "📊 From Live Monitor" : "📊 Canlı İzlemeden Al";
        if (BtnBackupLoadScan != null) BtnBackupLoadScan.Content = isEn ? "🧭 From Discovery Scan" : "🧭 Cihaz Keşfinden Al";
        if (BtnBackupReadLive != null) BtnBackupReadLive.Content = isEn ? "🔄 Read Live Values from Device" : "🔄 Bağlı Cihazdan Güncel Değerleri Oku";
        if (LblBackupSaveTitle != null) LblBackupSaveTitle.Text = isEn ? "💾 2. Save Device Backup" : "💾 2. Cihaz Yedeğini Kaydet (Backup)";
        if (LblBackupName != null) LblBackupName.Text = isEn ? "Backup Name *:" : "Yedek Adı *:";
        if (LblBackupNotes != null) LblBackupNotes.Text = isEn ? "Notes:" : "Açıklama:";
        if (BtnSaveSelectedBackup != null) BtnSaveSelectedBackup.Content = isEn ? "💾 Backup Selected" : "💾 Seçilenleri Yedekle";
        if (BtnSaveAllBackup != null) BtnSaveAllBackup.Content = isEn ? "💾 Backup All" : "💾 Tümünü Yedekle";
        if (BtnSaveBackupAs != null) BtnSaveBackupAs.Content = isEn ? "📂 Save Backup As (.json)" : "📂 Farklı Klasöre Kaydet (.backup.json)";
        if (LblBackupRestoreTitle != null) LblBackupRestoreTitle.Text = isEn ? "⚡ 3. Restore Backup to Device" : "⚡ 3. Yedeği Cihaza Geri Yükle (Restore)";
        if (LblSavedBackups != null) LblSavedBackups.Text = isEn ? "Saved Backups (backups\\):" : "Kayıtlı Yedek Dosyaları (backups\\):";
        if (BtnOpenBackupFile != null) BtnOpenBackupFile.Content = isEn ? "📂 Browse Backup File (.json)" : "📂 Bilgisayardan Yedek Dosyası Seç (.json)";
        if (BtnRestoreSelected != null) BtnRestoreSelected.Content = isEn ? "⚡ Restore Selected to Device" : "⚡ Seçilenleri Cihaza Yükle (Restore)";
        if (BtnRestoreAllWritable != null) BtnRestoreAllWritable.Content = isEn ? "⚡ Restore All Writable Registers" : "⚡ Tüm Yazılabilir Alanları Cihaza Yükle";
        if (BtnCancelBackupRestore != null) BtnCancelBackupRestore.Content = isEn ? "⏹ Stop Operation" : "⏹ İşlemi Durdur";
        if (BtnBackupSelAll != null) BtnBackupSelAll.Content = isEn ? "☑ Select All" : "☑ Tümünü Seç";
        if (BtnBackupSelNone != null) BtnBackupSelNone.Content = isEn ? "☐ Unselect All" : "☐ Seçimi Kaldır";
        if (BtnBackupSelWritable != null) BtnBackupSelWritable.Content = isEn ? "✏️ Writable Only (R/W)" : "✏️ Sadece Yazılabilirler (R/W)";
        if (RunBackupSelLabel != null) RunBackupSelLabel.Text = isEn ? "Selected: " : "Seçili: ";
        if (ColBakSel != null) ColBakSel.Header = isEn ? "Sel" : "Seç";
        if (ColBakName != null) ColBakName.Header = isEn ? "Parameter Name" : "Parametre Adı";
        if (ColBakArea != null) ColBakArea.Header = isEn ? "Area" : "Bölge";
        if (ColBakFc != null) ColBakFc.Header = isEn ? "FC (R/W)" : "FC (Oku/Yaz)";
        if (ColBakAccess != null) ColBakAccess.Header = isEn ? "Access" : "Erişim";
        if (ColBakVal != null) ColBakVal.Header = isEn ? "Backup Value" : "Yedek Değer";
        if (ColBakUnit != null) ColBakUnit.Header = isEn ? "Unit" : "Birim";
        if (ColBakRaw != null) ColBakRaw.Header = isEn ? "Raw (Hex)" : "Ham (Hex)";
        if (ColBakStatus != null) ColBakStatus.Header = isEn ? "Status / Restore Result" : "Durum / Restore Sonucu";

        // Tab 7: Manual Profile Builder
        if (LblBuilderMetaTitle != null) LblBuilderMetaTitle.Text = isEn ? "📋 1. Device & Profile Info" : "📋 1. Cihaz ve Profil Bilgisi";
        if (LblBuilderTooltipHint != null) LblBuilderTooltipHint.Text = isEn
            ? "💡 Hover your mouse over the blue circular (i) icon next to any field for detailed explanations and examples."
            : "💡 Detaylı açıklama ve örnekler için alanların yanındaki mavi (i) sembolünün üzerine gelin.";
        if (LblBuilderDevName != null) LblBuilderDevName.Text = isEn ? "Device Name *:" : "Cihaz Adı *:";
        if (LblBuilderProfId != null) LblBuilderProfId.Text = isEn ? "Profile ID (File):" : "Profil ID (Dosya):";
        if (ExpBuilderDeviceDetails != null) ExpBuilderDeviceDetails.Header = isEn
            ? "⚙️ Device Details & RS-485 Wiring Notes (Optional)"
            : "⚙️ Cihaz Detayları & RS-485 Kılavuz Notları (İsteğe Bağlı)";
        if (LblBuilderVendor != null) LblBuilderVendor.Text = isEn ? "Vendor (Brand):" : "Üretici (Marka):";
        if (LblBuilderModel != null) LblBuilderModel.Text = isEn ? "Model Code:" : "Model Kodu:";
        if (LblBuilderRev != null) LblBuilderRev.Text = isEn ? "Rev:" : "Sürüm:";
        if (LblBuilderDefaults != null) LblBuilderDefaults.Text = isEn ? "Default Endian:" : "Varsayılan Endian:";
        if (LblBuilderPollMs != null) LblBuilderPollMs.Text = isEn ? "Poll (ms):" : "Periyot (ms):";
        if (LblBuilderTimeoutMs != null) LblBuilderTimeoutMs.Text = "Timeout (ms):";
        if (LblBuilderDesc != null) LblBuilderDesc.Text = isEn ? "RS-485 Pinout & Setup Guide (Description):" : "RS-485 Pin & Haberleşme Açıklaması (Kılavuz Özeti):";
        if (LblBuilderPdfTitle != null) LblBuilderPdfTitle.Text = isEn ? "🪄 Paste PDF Line & Auto-Parse" : "🪄 PDF Satırı Yapıştır & Çözümle";
        if (BtnBuilderParsePdf != null) BtnBuilderParsePdf.Content = isEn ? "🪄 Parse Line (Fill Boxes)" : "🪄 Parse Et (Kutulara Doldur)";
        if (LblBuilderRegTitle != null) LblBuilderRegTitle.Text = isEn ? "⚡ 2. Quick Parameter (Register) Entry" : "⚡ 2. Hızlı Parametre (Register) Girişi";
        if (LblBuilderRegAddr != null) LblBuilderRegAddr.Text = isEn ? "1) Address:" : "1) Adres:";
        if (LblBuilderRegName != null) LblBuilderRegName.Text = isEn ? "2) Param Name *:" : "2) Parametre Adı *:";
        if (LblBuilderQuickFormat != null) LblBuilderQuickFormat.Text = isEn ? "3) Data & Scale:" : "3) Veri & Ondalık:";
        if (LblBuilderRegUnit != null) LblBuilderRegUnit.Text = isEn ? "4) Unit (°C/Hz):" : "4) Birim (°C/Hz):";
        if (LblBuilderRegDesc != null) LblBuilderRegDesc.Text = isEn ? "Note:" : "Not:";
        if (ExpBuilderAdvanced != null) ExpBuilderAdvanced.Header = isEn
            ? "⚙️ Advanced Settings (Area, Endian, Access, Scale/Offset, Alarms, Bits)"
            : "⚙️ Gelişmiş Ayarlar (Bölge, Endian, Erişim, Scale/Ofset, Alarm, Bitler)";
        if (LblBuilderRegId != null) LblBuilderRegId.Text = isEn ? "Short ID:" : "Kısa Kod (ID):";
        if (LblBuilderRegArea != null) LblBuilderRegArea.Text = isEn ? "Modbus Area:" : "Modbus Bölgesi:";
        if (ChkBuilderOneBased != null) ChkBuilderOneBased.Content = isEn ? "1-Based" : "1-Tabanlı";
        if (LblBuilderRegType != null) LblBuilderRegType.Text = isEn ? "Data Type:" : "Veri Tipi:";
        if (LblBuilderRegLen != null) LblBuilderRegLen.Text = isEn ? "Len:" : "Boyut:";
        if (LblBuilderRegEndian != null) LblBuilderRegEndian.Text = isEn ? "Endian (Order):" : "Endian (Sıra):";
        if (LblBuilderRegAccess != null) LblBuilderRegAccess.Text = isEn ? "Access:" : "Erişim:";
        if (LblBuilderRegScale != null) LblBuilderRegScale.Text = isEn ? "Scale (Factor):" : "Scale (Ölçek):";
        if (LblBuilderRegOffset != null) LblBuilderRegOffset.Text = isEn ? "Offset:" : "Ofset:";
        if (LblBuilderRegAlarms != null) LblBuilderRegAlarms.Text = isEn ? "Alarm Low:" : "Alt Alarm:";
        if (LblBuilderRegAlarmHigh != null) LblBuilderRegAlarmHigh.Text = isEn ? "Alarm High:" : "Üst Alarm:";
        if (LblBuilderRegBits != null) LblBuilderRegBits.Text = isEn ? "Bit Labels:" : "Bit Etiketleri:";
        if (BtnBuilderAddReg != null) BtnBuilderAddReg.Content = isEn ? "➕ Add to List" : "➕ Listeye Ekle";
        if (BtnBuilderUpdateReg != null) BtnBuilderUpdateReg.Content = isEn ? "✏️ Update Selected" : "✏️ Seçiliyi Güncelle";
        if (BtnBuilderDeleteReg != null) BtnBuilderDeleteReg.Content = isEn ? "🗑 Delete Selected" : "🗑 Seçiliyi Sil";
        if (BtnBuilderNew != null) BtnBuilderNew.Content = isEn ? "📄 New Blank Profile" : "📄 Yeni Boş Profil";
        if (BtnBuilderLoadActive != null) BtnBuilderLoadActive.Content = isEn ? "📥 Load Active Profile to Edit" : "📥 Aktif Profili Düzenlemeye Al";
        if (BtnBuilderMoveUp != null) BtnBuilderMoveUp.Content = isEn ? "⬆️ Up" : "⬆️ Yukarı";
        if (BtnBuilderMoveDown != null) BtnBuilderMoveDown.Content = isEn ? "⬇️ Down" : "⬇️ Aşağı";
        if (BtnBuilderSaveCatalog != null) BtnBuilderSaveCatalog.Content = isEn ? "✅ Save to Library & Load into Monitor" : "✅ Kütüphaneye Kaydet & Canlı İzlemeye Yükle";
        if (BtnBuilderSaveAs != null) BtnBuilderSaveAs.Content = isEn ? "💾 Save As (.json)" : "💾 Farklı Kaydet (.json)";
        if (ColBldName != null) ColBldName.Header = isEn ? "Parameter Name" : "Parametre Adı";
        if (ColBldArea != null) ColBldArea.Header = isEn ? "Area" : "Bölge";
        if (ColBldFc != null) ColBldFc.Header = isEn ? "FC (R/W)" : "FC (Oku/Yaz)";
        if (ColBldAddr != null) ColBldAddr.Header = isEn ? "Offset (0-Base)" : "Offset (0-Baz)";
        if (ColBldHmi != null) ColBldHmi.Header = "HMI (Monitouch)";
        if (ColBldModicon != null) ColBldModicon.Header = isEn ? "Modicon (1-Base)" : "Modicon (1-Baz)";
        if (ColBldType != null) ColBldType.Header = isEn ? "Type" : "Tip";
        if (ColBldLen != null) ColBldLen.Header = isEn ? "Len" : "Boyut";
        if (ColBldAccess != null) ColBldAccess.Header = isEn ? "Access" : "Erişim";
        if (ColBldUnit != null) ColBldUnit.Header = isEn ? "Unit" : "Birim";
        if (ColBldBits != null) ColBldBits.Header = isEn ? "Bit Labels" : "Bit Etiketleri";
        if (ColBldDesc != null) ColBldDesc.Header = isEn ? "Description" : "Açıklama";
        ApplyProfileBuilderTooltips(isEn);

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
        if (ChkMoveChangedToTop != null) ChkMoveChangedToTop.Content = isEn ? "🔼 Move Changed to Top" : "🔼 Değişenleri Üste Taşı";
        if (LblManualOp != null) LblManualOp.Text = isEn ? "Single Op:" : "Tekil İşlem:";
        if (LblManualAddr != null) LblManualAddr.Text = isEn ? "Addr:" : "Adr:";
        if (LblManualCount != null) LblManualCount.Text = isEn ? "Qty:" : "Adet:";
        if (LblManualVal != null) LblManualVal.Text = isEn ? "Val:" : "Değer:";
        if (BtnManualExec != null) BtnManualExec.Content = isEn ? "Execute" : "Çalıştır";

        if (ColRegPinTop != null) ColRegPinTop.Header = isEn ? "Pin Top" : "Üst Sırada";
        if (ColRegName != null) ColRegName.Header = isEn ? "Parameter Name" : "Parametre Adı";
        if (ColRegFc != null) ColRegFc.Header = isEn ? "FC (R/W)" : "FC (Oku/Yaz)";
        if (ColRegAddr != null) ColRegAddr.Header = isEn ? "Offset (0-Base)" : "Offset (0-Baz)";
        if (ColRegHmi != null) ColRegHmi.Header = "HMI (Monitouch)";
        if (ColRegModicon != null) ColRegModicon.Header = isEn ? "Modicon (1-Base)" : "Modicon (1-Baz)";
        if (ColRegType != null) ColRegType.Header = isEn ? "Type" : "Tip";
        if (ColRegAccess != null) ColRegAccess.Header = isEn ? "Access" : "Erişim";
        if (ColRegPrevVal != null) ColRegPrevVal.Header = isEn ? "Prev Value" : "Eski Değeri";
        if (ColRegVal != null) ColRegVal.Header = isEn ? "Value" : "Değer";
        if (ColRegUnit != null) ColRegUnit.Header = isEn ? "Unit" : "Birim";
        if (ColRegWrite != null) ColRegWrite.Header = isEn ? "Write Value" : "Değer Yaz";
        if (ColRegRaw != null) ColRegRaw.Header = isEn ? "Raw (Hex)" : "Ham (Hex)";
        if (ColRegBit != null) ColRegBit.Header = isEn ? "Bit / Status" : "Bit / Durum";

        if (LblSelectedParamTitle != null) LblSelectedParamTitle.Text = isEn ? "📌 Selected Parameter Details" : "📌 Seçili Parametre Detayı";
        if (LblPlcHmiGuideTitle != null) LblPlcHmiGuideTitle.Text = isEn ? "📋 PLC & HMI Address Equivalents:" : "📋 PLC & HMI Adres Yazılış Karşılıkları:";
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
        if (LblAutoScanTitle != null) LblAutoScanTitle.Text = isEn ? "🚀 Auto Address Scanner & Preliminary Profile Builder" : "🚀 Otomatik Adres Tarayıcı & Ön Profil Oluşturucu";
        if (LblScanStart != null) LblScanStart.Text = isEn ? "From:" : "Baş:";
        if (LblScanEnd != null) LblScanEnd.Text = isEn ? "To:" : "Bit:";
        if (BtnStartAutoScan != null) BtnStartAutoScan.Content = isEn ? "▶ Scan Range" : "▶ Aralığı Tara";
        if (BtnStartSmartFullScan != null) BtnStartSmartFullScan.Content = isEn ? "⚡ Scan All Common Addresses" : "⚡ Tüm Yaygın Adresleri Tara";
        if (BtnCancelAutoScan != null) BtnCancelAutoScan.Content = isEn ? "⏹ Stop" : "⏹ Durdur";
        if (ChkScanOnlyActive != null) ChkScanOnlyActive.Content = isEn ? "List responding (active) only" : "Sadece cevap alınanları listele";
        if (LblAutoScanProfName != null) LblAutoScanProfName.Text = isEn ? "Profile Name:" : "Ön Profil Adı:";
        if (BtnCreateAutoScanProfile != null) BtnCreateAutoScanProfile.Content = isEn ? "💾 Create & Save Preliminary Profile" : "💾 Cevap Alınanlardan Ön Profil Oluştur & Kaydet";
        if (ColScanArea != null) ColScanArea.Header = isEn ? "Area" : "Bölge";
        if (ColScanAddr != null) ColScanAddr.Header = isEn ? "Offset (0-Base)" : "Offset (0-Baz)";
        if (ColScanStatus != null) ColScanStatus.Header = isEn ? "Status" : "Durum";
        if (ColScanDetail != null) ColScanDetail.Header = isEn ? "HMI / Modicon & Read Value" : "HMI / Modicon & Okunan Değer";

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
                ? "1. RS-485 / MODBUS WORKSPACE (BLUE MODE — 10 TABS)\n" +
                  "-------------------------------------------------\n" +
                  "  1) 🔌 Connection\n" +
                  "     - Modbus RTU, ASCII, TCP and RTU-over-TCP support.\n" +
                  "     - Baud (1200..115200), Data Bits (8/7), Parity, Stop Bits, Slave ID, Smart Serial Device Presence Verification, and active profile RS-485 wiring guide.\n\n" +
                  "  2) 🔍 Auto Device Finder\n" +
                  "     - Individual checkboxes for Baud, Data Bits (8/7), Parity, Stop Bits & Slave ID (or TCP IP/Port scan).\n" +
                  "     - Instant '⏹ Stop Scan' and one-click '⚡ Connect' directly into Live Monitor.\n\n" +
                  "  3) 📊 Live Monitor & Control\n" +
                  "     - 'Pin Top' checkbox (far left) locks key parameters at the very top of the table.\n" +
                  "     - Optional '🔼 Move Changed to Top' automatically moves changing rows directly below pinned rows.\n" +
                  "     - 'Prev Value' column preserves the pre-change reading right next to 'Value'.\n" +
                  "     - Automatic PLC & HMI columns: FC (x03/x06, x03/x16, x04 RO), Offset (0-Base), Hex, HMI (Monitouch 4-00151), Modicon (40151), plus 13-Format Live Inspector & '💾 Backup / Restore'.\n\n" +
                  "  4) 🧭 Discovery & Address Scan\n" +
                  "     - Device ID (FC 43/14 + signature probe) and SunSpec ('SunS') model scanner.\n" +
                  "     - One-click multi-area scan (Holding + Input + Coil + Discrete), '⚡ Scan All Common Addresses', and 'List responding (active) only'.\n" +
                  "     - '💾 Create & Save Preliminary Profile' from responding addresses and '💾 Backup / Restore' transfer.\n\n" +
                  "  5) 🛠️ Smart Profile Builder\n" +
                  "     - Method 2: '🪄 Paste PDF Line & Parse' auto-fills Address, Area, Access, Type, Scale, Unit & Notes.\n" +
                  "     - Method 1: 4-box Quick Entry + collapsible '⚙️ Advanced Settings' + circular blue (i) hover tooltips.\n\n" +
                  "  6) 📡 Hex Sniffer\n" +
                  "     - Live TX/RX raw Hex wire frames (MBAP/Slave, PDU, CRC-16/LRC), search, pause and CSV/TXT export.\n\n" +
                  "  7) 📈 Trend & Data Logging\n" +
                  "     - Real-time zoomable ScottPlot chart for Trend-checked registers (and RS-232 extracted values) with simultaneous CSV & SQLite logging.\n\n" +
                  "  8) 🔔 Alarms & System Logs\n" +
                  "     - Low/High alarm history and chronological system/communication logs.\n\n" +
                  "  9) 💾 Backup / Restore\n" +
                  "     - Load data from Discovery Scan or Live Monitor (or '🔄 Read Live Values'), save named lossless backups (backups\\*.backup.json) of all or selected rows.\n" +
                  "     - Restore all writable fields or selected rows only (FC 05/06/16) safely back to any connected device.\n\n" +
                  " 10) 🎨 Theme-Lang-Help\n" +
                  "     - Light/Dark theme, Turkish/English language, quick guide and full Help Window.\n\n" +
                  "2. PLC vs HMI ADDRESS CONVERSION & 20 BUILT-IN PROFILES\n" +
                  "-------------------------------------------------------\n" +
                  "  - Coil (R/W)        : Offset 150 (0x0096) | FC x01 / x05 | Monitouch 0-00151 | Modicon 00151\n" +
                  "  - Discrete In (RO)  : Offset 150 (0x0096) | FC x02 (RO)  | Monitouch 1-00151 | Modicon 10151\n" +
                  "  - Input Reg (RO)    : Offset 1000(0x03E8) | FC x04 (RO)  | Monitouch 3-01001 | Modicon 31001\n" +
                  "  - Holding Reg (R/W) : Offset 150 (0x0096) | FC x03 / x06 | Monitouch 4-00151 | Modicon 40151 (32-bit: x16)\n\n" +
                  "  20 Built-In Profiles:\n" +
                  "  - VFDs     : Delta VFD, Siemens SINAMICS V20, Schneider Altivar, ABB ACS\n" +
                  "  - PID Temp : Autonics TK4S / TM4, Delta DTB / DTC, ENDA ET4420, Omron E5DC / EJ1, Fuji PUM\n" +
                  "  - PLCs     : Delta DVP, Siemens S7-1200 / S7-1500, Fatek FBs\n" +
                  "  - Loadcell : Laumas TLB485, Baykon BX11 / Esit, Puls HGX-1050, STAUFF LPM-II-plus, Carel uChiller, PM-100\n\n" +
                  "3. RS-232 / SERIAL TEST WORKSPACE (ORANGE MODE — 3 TABS)\n" +
                  "--------------------------------------------------------\n" +
                  "  1) 🔌 RS-232 Connection & Pins : Framing, Flow Control, Checksums, live DTR/RTS (+12V), live CTS/DSR/CD LEDs, DB9 Null-Modem (2<->3) & Loopback Test.\n" +
                  "  2) 🖥️ RS-232 Free Terminal     : Green '▶ Start' / Red '⏹ Stop', ASCII/HEX sender, periodic send, presets & Live Numeric Extractor to Trend.\n" +
                  "  3) 🔍 RS-232 Auto-Baud Finder  : Passive Listening + Active Query auto-detects Baud (1200..115200), Data Bits (8/7), Parity & Stop Bits.\n\n" +
                  "4. CONTACT: asriakdeniz@gmail.com - www.asriakdeniz.com"
                : "1. RS-485 / MODBUS ÇALIŞMA ALANI (MAVİ MOD — 10 SEKME)\n" +
                  "------------------------------------------------------\n" +
                  "  1) 🔌 Bağlantı\n" +
                  "     - Modbus RTU, ASCII, TCP ve RTU-over-TCP desteği.\n" +
                  "     - Baud (1200..115200), Data Bit (8/7), Parity, Stop Biti, Slave ID, Akıllı Seri Cihaz Doğrulaması ve aktif profil RS-485 bağlantı özeti.\n\n" +
                  "  2) 🔍 Otomatik Cihaz Bulma\n" +
                  "     - Tek tek seçilebilir Baud, Data Bit (8/7), Parity, Stop Biti ve Slave ID (veya TCP IP/Port) taraması.\n" +
                  "     - Anında '⏹ Taramayı Durdur' ve bulunan cihaza tek tıkla '⚡ Bağlan'.\n\n" +
                  "  3) 📊 Canlı İzleme ve Kontrol\n" +
                  "     - En soldaki 'Üst Sırada' kutusu seçili parametreleri her zaman tablonun en üstünde sabit tutar.\n" +
                  "     - '🔼 Değişenleri Üste Taşı' aktifse değeri değişen satırlar otomatik olarak 'Üst Sırada' işaretlilerin hemen altına taşınır.\n" +
                  "     - 'Eski Değeri' sütunu değişim öncesi okunan değeri 'Değer' sütununun yanında gösterir.\n" +
                  "     - Otomatik PLC/HMI sütunları: FC (Oku/Yaz), Offset (0-Baz), Hex, HMI (Monitouch 4-00151), Modicon (40151), 13-Tip Çözümleyici ve '💾 Backup / Restore'.\n\n" +
                  "  4) 🧭 Cihaz Keşfi & Adres Tarama\n" +
                  "     - FC 43/14 + imza testi ve SunSpec ('SunS') tarayıcı.\n" +
                  "     - Tek tuşla Tüm Bölgeler (Holding + Input + Coil + Discrete), '⚡ Tüm Yaygın Adresleri Tara' ve 'Sadece cevap alınanları listele'.\n" +
                  "     - Cevap alınan adreslerden '💾 Ön Profil Oluştur & Kaydet' ve '💾 Backup (Yedekle / Geri Yükle)' aktarımı.\n\n" +
                  "  5) 🛠️ Profil Oluşturucu\n" +
                  "     - Yöntem 2: '🪄 PDF Satırı Yapıştır & Çözümle (Parse Et)' ile Adres, Bölge, Erişim, Veri Tipi, Ölçek, Birim ve Not alanlarını otomatik doldurma.\n" +
                  "     - Yöntem 1: 4 kutuluk Hızlı Giriş + açılır '⚙️ Gelişmiş Ayarlar' + mavi yuvarlak (i) bilgi rozetleri.\n\n" +
                  "  6) 📡 Hex Sniffer\n" +
                  "     - Canlı TX/RX ham Hex paketleri (MBAP/Slave, PDU, CRC-16/LRC), arama, duraklatma ve CSV/TXT dışa aktarma.\n\n" +
                  "  7) 📈 Trend ve Veri Kaydı\n" +
                  "     - Trend seçili parametreler (ve RS-232 ayıklanan değerler) için canlı ScottPlot grafiği ile eşzamanlı CSV ve SQLite kaydı.\n\n" +
                  "  8) 🔔 Alarmlar ve Günlük\n" +
                  "     - Alt/Üst limit alarm geçmişi ve zaman damgalı sistem/iletişim günlüğü.\n\n" +
                  "  9) 💾 Backup / Restore\n" +
                  "     - Cihaz Keşfi veya Canlı İzleme'den verileri alıp (veya '🔄 Bağlı Cihazdan Güncel Değerleri Oku' ile tazeleyip) tümünü veya seçilenleri backups\\*.backup.json olarak yedekleme.\n" +
                  "     - Cihaza bağlandığınızda tüm yazılabilir alanları veya sadece seçtiğiniz satırları (FC 05/06/16) güvenle geri yükleme (Restore).\n\n" +
                  " 10) 🎨 Tema-Dil-Yardım\n" +
                  "     - Açık/Koyu tema, Türkçe/İngilizce dil seçimi, hızlı kılavuz ve detaylı Yardım Penceresi.\n\n" +
                  "2. PLC vs HMI ADRES DÖNÜŞÜMÜ VE 20 HAZIR CİHAZ PROFİLİ\n" +
                  "------------------------------------------------------\n" +
                  "  - Coil (Çıkış R/W)  : Offset 150 (0x0096) | FC x01 / x05 | Monitouch 0-00151 | Modicon 00151\n" +
                  "  - Discrete In (RO)  : Offset 150 (0x0096) | FC x02 (RO)  | Monitouch 1-00151 | Modicon 10151\n" +
                  "  - Input Reg (RO)    : Offset 1000(0x03E8) | FC x04 (RO)  | Monitouch 3-01001 | Modicon 31001\n" +
                  "  - Holding Reg (R/W) : Offset 150 (0x0096) | FC x03 / x06 | Monitouch 4-00151 | Modicon 40151 (32-bit: x16)\n\n" +
                  "  20 Hazır Endüstriyel Profil:\n" +
                  "  - Sürücüler (VFD) : Delta VFD, Siemens SINAMICS V20, Schneider Altivar, ABB ACS\n" +
                  "  - Isı / PID       : Autonics TK4S / TM4, Delta DTB / DTC, ENDA ET4420, Omron E5DC / EJ1, Fuji PUM\n" +
                  "  - PLC Haritaları  : Delta DVP, Siemens S7-1200 / S7-1500, Fatek FBs\n" +
                  "  - Loadcell/Diğer  : Laumas TLB485, Baykon BX11 / Esit, Puls HGX-1050, STAUFF LPM-II-plus, Carel uChiller, PM-100\n\n" +
                  "3. RS-232 / SERİ TEST ÇALIŞMA ALANI (TURUNCU MOD — 3 SEKME)\n" +
                  "-----------------------------------------------------------\n" +
                  "  1) 🔌 RS-232 Bağlantı & Pinler : Çerçeve, Akış Kontrolü, Checksum, canlı DTR/RTS (+12V), CTS/DSR/CD LED'leri, DB9 Null-Modem (2<->3) & Loopback Test.\n" +
                  "  2) 🖥️ RS-232 Serbest Terminal  : Yeşil '▶ Başlat' / Kırmızı '⏹ Durdur', ASCII/HEX gönderici, periyodik gönderim, hızlı komutlar & Canlı Değer Ayıklayıcı.\n" +
                  "  3) 🔍 RS-232 Oto-Baud Bulucu   : Pasif Dinleme + Aktif Sorgu ile Baud (1200..115200), Data Bit (8/7), Parity ve Stop bitini otomatik tespit.\n\n" +
                  "4. GELİŞTİRİCİ & İLETİŞİM: asriakdeniz@gmail.com - www.asriakdeniz.com";
        }

        UpdateTopmostButton();
        UpdateDynamicActionButtons();
        if (_helpWindow is { IsVisible: true })
            _helpWindow.SetLanguage(_currentLanguage, notifyParent: false);
    }

    private void ApplyProfileBuilderTooltips(bool isEn)
    {
        // Tooltips are attached EXCLUSIVELY to the circular (i) badge next to each field!
        SetTip(InfoBuilderMetaTitle, isEn
            ? "📋 1. DEVICE & PROFILE HEADER METADATA\n" +
              "Defines the identity, manufacturer details, default communication parameters, and wiring notes of the device profile.\n" +
              "These fields correspond to 'profileId', 'deviceInfo', 'defaults', and 'notes' in the JSON profile schema."
            : "📋 1. CİHAZ VE PROFİL ÜST BİLGİLERİ\n" +
              "Oluşturduğunuz cihaz profilinin kimlik, üretici, varsayılan haberleşme ve RS-485 bağlantı kılavuzu bilgilerini içerir.\n" +
              "Bu alanlar JSON profil dosyasındaki 'profileId', 'deviceInfo', 'defaults' ve 'notes' bölümlerini oluşturur.");

        SetTip(InfoBuilderDevName, isEn
            ? "🏷️ DEVICE NAME (Required)\n" +
              "• WHAT IS IT? The human-readable device/model title displayed in the '📋 Device Profile' dropdown list.\n" +
              "• WHAT TO WRITE? Write the brand, model, and device category clearly.\n" +
              "• EXAMPLES:\n" +
              "  - 'Omron 3G3MX2 VFD Inverter'\n" +
              "  - 'Autonics TK4S Temperature Controller'\n" +
              "  - 'Schneider PM5350 Energy Analyzer'\n" +
              "  - 'Custom Machine PLC Map'"
            : "🏷️ CİHAZ ADI (Zorunlu Alan)\n" +
              "• NEDİR? Programın '📋 Cihaz Profili' açılır listesinde (ComboBox) görünecek olan anlaşılır cihaz ve model adıdır.\n" +
              "• NE YAZILMALI? Marka, model ve cihaz tipini birlikte yazmanız önerilir.\n" +
              "• ÖRNEKLER:\n" +
              "  - 'Omron 3G3MX2 VFD İnverter'\n" +
              "  - 'Autonics TK4S Sıcaklık Kontrol Cihazı'\n" +
              "  - 'Schneider PM5350 Enerji Analizörü'\n" +
              "  - 'Özel Makine PLC Haritası'");

        SetTip(InfoBuilderProfId, isEn
            ? "🆔 PROFILE ID / FILE NAME (profileId)\n" +
              "• WHAT IS IT? The unique identifier and file name (<profileId>.json) saved inside the 'profiles/' folder.\n" +
              "• WHAT TO WRITE? Use lowercase letters, digits, and hyphens (-) without spaces (e.g. 'omron-3g3mx2-vfd').\n" +
              "  If left blank or default, it is automatically generated from the Device Name."
            : "🆔 PROFİL ID / DOSYA ADI (profileId)\n" +
              "• NEDİR? Profilin 'profiles/' klasörüne kaydedilirken kullanılacak benzersiz kimliği ve dosya adıdır (<Profil_ID>.json).\n" +
              "• NE YAZILMALI? Türkçe karakter ve boşluk içermeyen küçük harf, rakam ve tire (-) kullanılması önerilir.\n" +
              "• ÖRNEKLER:\n" +
              "  - 'omron-3g3mx2-vfd'  --> profiles/omron-3g3mx2-vfd.json olarak kaydedilir\n" +
              "  - 'autonics-tk4s'\n" +
              "  - 'ozel-plc-v1'");

        SetTip(InfoBuilderVendor, isEn
            ? "🏭 VENDOR / BRAND NAME (deviceInfo.vendorName)\n" +
              "• WHAT IS IT? The manufacturer or brand name of the device.\n" +
              "• WHY USE IT? Used for profile documentation and automatic FC 43/14 device identity matching.\n" +
              "• EXAMPLES: 'Omron', 'Autonics', 'Carel', 'STAUFF', 'Siemens', 'Schneider', 'Delta'."
            : "🏭 ÜRETİCİ / MARKA ADI (deviceInfo.vendorName)\n" +
              "• NEDİR? Cihazın üretici firması veya markasıdır.\n" +
              "• NEDEN YAZILIR? Profil dokümantasyonu ve FC 43/14 otomatik cihaz kimliği eşleştirmesi için kullanılır.\n" +
              "• ÖRNEKLER: 'Omron', 'Autonics', 'Carel', 'STAUFF', 'Siemens', 'Schneider', 'Delta'.");

        SetTip(InfoBuilderModel, isEn
            ? "📦 MODEL / PRODUCT CODE (deviceInfo.productCode)\n" +
              "• WHAT IS IT? The exact model or part number of the device.\n" +
              "• EXAMPLES: '3G3MX2', 'TK4S-14RN', 'uChiller', 'PPC-04-plus', 'PM5350', 'S7-1200'."
            : "📦 MODEL / ÜRÜN KODU (deviceInfo.productCode)\n" +
              "• NEDİR? Cihazın tam model veya sipariş kodudur.\n" +
              "• ÖRNEKLER: '3G3MX2', 'TK4S-14RN', 'uChiller', 'PPC-04-plus', 'PM5350', 'S7-1200'.");

        SetTip(InfoBuilderRev, isEn
            ? "🔖 REVISION / VERSION (deviceInfo.revision)\n" +
              "• WHAT IS IT? Firmware revision of the device or version of this register map.\n" +
              "• EXAMPLES: '1.0', 'v2.1', 'Rev.A'."
            : "🔖 SÜRÜM / REVİZYON (deviceInfo.revision)\n" +
              "• NEDİR? Cihazın yazılım versiyonu veya oluşturduğunuz profilin sürüm numarasıdır.\n" +
              "• ÖRNEKLER: '1.0', 'v2.1', 'Rev.A'.");

        SetTip(InfoBuilderDefEndian, isEn
            ? "⚙️ DEFAULT ENDIAN / BYTE ORDER (defaults.defaultByteOrder)\n" +
              "• WHAT IS IT? Default byte/word ordering applied to 32-bit (2 registers) and 64-bit (4 registers) values in this profile:\n" +
              "  - ABCD (Big-Endian / Standard) : High Word first, Low Word second. Used by ~80% of devices (Omron, Siemens, Autonics, STAUFF, Delta).\n" +
              "  - CDAB (Word-Swapped)          : Low Word first, High Word second. Used by Carel uChiller, Schneider, Modicon PLCs.\n" +
              "  - BADC (Byte-Swapped)          : High/Low bytes swapped inside each 16-bit word.\n" +
              "  - DCBA (Little-Endian)         : Both words and bytes reversed."
            : "⚙️ VARSAYILAN ENDIAN / BAYT SIRALAMASI (defaults.defaultByteOrder)\n" +
              "• NEDİR? Bu profilde 32-bit (2 register) ve 64-bit (4 register) veriler için varsayılan kelime/bayt dizilimidir:\n" +
              "  - ABCD (Big-Endian / Standart) : İlk register Üst Kelime (HI), ikinci register Alt Kelime (LO). Cihazların %80'i (Omron, Siemens, Autonics, STAUFF, Delta) ABCD kullanır.\n" +
              "  - CDAB (Word-Swapped / Kelime Ters): İlk register Alt Kelime (LO), ikinci register Üst Kelime (HI). Carel uChiller, Schneider Electric ve Modicon PLC'ler CDAB kullanır.\n" +
              "  - BADC (Byte-Swapped)          : Her 16-bit kelimenin içindeki 2 bayt yer değiştirmiştir.\n" +
              "  - DCBA (Little-Endian)         : Hem kelime hem bayt sırası tamamen terstir.");

        SetTip(InfoBuilderPollMs, isEn
            ? "⏱️ DEFAULT POLL INTERVAL (defaults.pollIntervalMs)\n" +
              "• WHAT IS IT? How often cyclic live reading repeats in milliseconds when this profile is loaded.\n" +
              "• RECOMMENDED VALUES:\n" +
              "  - '500' or '1000' ms : Ideal for RS-485 serial devices (9600 / 19200 baud).\n" +
              "  - '100' to '250' ms  : Suitable for high-speed Modbus TCP or 115200 baud serial lines."
            : "⏱️ VARSAYILAN OKUMA PERİYODU (defaults.pollIntervalMs)\n" +
              "• NEDİR? Bu profil yüklendiğinde Canlı İzleme ekranında parametrelerin kaç milisaniyede bir döngüsel okunacağıdır.\n" +
              "• ÖNERİLEN DEĞERLER:\n" +
              "  - '500' veya '1000' ms : Standart RS-485 seri cihazlar (9600 / 19200 baud) için en sağlıklı değerdir.\n" +
              "  - '100' - '250' ms     : Modbus TCP veya 115200 baud hızlı hatlar için uygundur.");

        SetTip(InfoBuilderTimeoutMs, isEn
            ? "⌛ DEFAULT RESPONSE TIMEOUT (defaults.timeoutMs)\n" +
              "• WHAT IS IT? Maximum time in milliseconds to wait for a reply from the device before reporting a Timeout error.\n" +
              "• RECOMMENDED VALUES:\n" +
              "  - '1000' ms : Standard for most RS-485 and TCP devices.\n" +
              "  - '2000' ms : For slow sensors or heavily loaded multi-drop RS-485 lines."
            : "⌛ VARSAYILAN ZAMAN AŞIMI / TIMEOUT (defaults.timeoutMs)\n" +
              "• NEDİR? Cihaza sorgu gönderildikten sonra yanıt gelmezse kaç milisaniye (ms) sonra Timeout hatası verileceğidir.\n" +
              "• ÖNERİLEN DEĞERLER:\n" +
              "  - '1000' ms : Çoğu RS-485 ve TCP cihaz için standarttır.\n" +
              "  - '2000' ms : Yavaş yanıt veren sensörler veya uzun RS-485 hatları için.");

        SetTip(InfoBuilderDesc, isEn
            ? "🔌 RS-485 PINOUT & COMMUNICATION GUIDE (notes)\n" +
              "• WHAT IS IT? Reference notes shown to the technician in the '🔌 Device Wiring & RS-485 Guide' panel when this profile is loaded.\n" +
              "• WHAT TO WRITE? Terminal numbers (A+/B-), default Baud/Parity/Slave ID, and menu parameters needed to enable Modbus.\n" +
              "• EXAMPLE: 'Terminals: Pin 13=RS485+, Pin 14=RS485-. Default: 9600 8-N-1, Slave ID=1. Set parameter C071=05 in menu.'"
            : "🔌 RS-485 PİN & HABERLEŞME AÇIKLAMASI (Kılavuz Özeti)\n" +
              "• NEDİR? Bu profil seçildiğinde '🔌 Bağlantı' ve '📊 Canlı İzleme' sekmelerindeki kılavuz kutusunda teknisyene gösterilecek bağlantı özetidir.\n" +
              "• NE YAZILMALI? Cihazın RS-485 klemens uçları (A+/B-), fabrika çıkış Baud/Parity/Slave ID değerleri ve cihaz menüsünden Modbus'ın nasıl açıldığı yazılır.\n" +
              "• ÖRNEK: 'RS-485 Klemens: Pin 1=D+(A), Pin 2=D-(B), Pin 3=GND. Varsayılan: 9600 Baud, 8-N-1, Slave ID=1. Menüden C071=05 ayarlayın.'");

        SetTip(InfoBuilderPdfPaste, isEn
            ? "🪄 PASTE PDF MANUAL LINE & AUTO-PARSE (METHOD 2)\n" +
              "• HOW IT WORKS:\n" +
              "  Copy a register row directly from your device's PDF manual or datasheet, paste it into this box, and click '🪄 Parse Line (Fill Boxes)'.\n" +
              "• WHAT IT EXTRACTS AUTOMATICALLY:\n" +
              "  1) Address & Area : Recognizes '40001(0000)' (Holding R/W), '31001(03E8)' (Input RO), '00001' (Coil), '10001' (Discrete), or '0x2000' Hex.\n" +
              "  2) Parameter Name : Extracts the clean title (e.g. 'CH1 SV Temperature Setting').\n" +
              "  3) DataType & Scale: Detects temperature/decimals ('℃/℉', '0.1', '0.01', 'Float32') and selects the matching DataType & Scale.\n" +
              "  4) Unit, Bits & Note: Fills Unit ('°C', 'Hz', 'bar'), Bit Labels ('0:Run, 1:Stop'), and Description automatically.\n" +
              "• EXAMPLE PDF PASTE:\n" +
              "  40001(0000) 40001(0000) CH1 SV Temperature Setting Value controlled currently SV Low Limit~SV High Limit ℃/℉ 0"
            : "🪄 PDF / KILAVUZ SATIRI YAPIŞTIR & OTOMATİK ÇÖZÜMLE (YÖNTEM 2)\n" +
              "• NASIL KULLANILIR?\n" +
              "  Cihazın PDF kullanım kılavuzundaki tablodan bir satırı fareyle seçip kopyalayın, bu kutuya yapıştırın ve '🪄 Parse Et (Kutulara Doldur)' butonuna tıklayın.\n" +
              "• NELERİ OTOMATİK AYIKLAR?\n" +
              "  1) Adres, Bölge ve Erişim : '40001(0000)' yazısından 4xxxx -> HoldingRegister (ReadWrite) ve 0-Tabanlı Adres=0 olduğunu;\n" +
              "                              '31001(03E8)' yazısından 3xxxx -> InputRegister (ReadOnly) ve Adres=1000 olduğunu;\n" +
              "                              '00001' -> Coil, '10001' -> DiscreteInput veya '0x2000' -> Hex adres olduğunu otomatik bulur.\n" +
              "  2) Parametre Adı          : Adres ve açıklamaları ayıklayıp temiz başlığı ('CH1 SV Temperature Setting') yazar.\n" +
              "  3) Veri Tipi ve Scale     : '℃/℉', '-199.9~999.9', '0.1', '0.01', 'Float32' ifadelerinden Int16/UInt16/Float32 ve Scale (0.1 / 0.01 / 1) değerini seçer.\n" +
              "  4) Birim, Bitler ve Not   : Birimi ('°C', 'Hz', 'bar'), varsa '0:Run, 1:Stop' bit etiketlerini ve açıklama notunu ilgili kutulara doldurur.\n" +
              "• ÖRNEK PDF SATIRI:\n" +
              "  40001(0000) 40001(0000) CH1 SV Temperature Setting Value controlled currently SV Low Limit~SV High Limit ℃/℉ 0");

        SetTip(InfoBuilderQuickFormat, isEn
            ? "⚡ QUICK DATA & DECIMAL PRESET (METHOD 1)\n" +
              "Instead of manually setting DataType, Length, and Scale separately, choose one preset and the app configures all three automatically:\n\n" +
              "• Integer (±Int16, Scale = 1)           : Whole numbers without decimals (-32768..+32767).\n" +
              "• 1 Decimal — 0.1 (e.g. 245 -> 24.5 °C) : Temperature controllers (Autonics, Omron) and sensors with 0.1 resolution (Int16, Scale=0.1).\n" +
              "• 2 Decimals — 0.01 (5000 -> 50.00 Hz)  : VFD Inverter frequency, pressure 0.01 bar (UInt16, Scale=0.01).\n" +
              "• 3 Decimals — 0.001 (1250 -> 1.250)    : High-precision 3-decimal integer values (Int16, Scale=0.001).\n" +
              "• Unsigned Integer (UInt16, 0..65535)   : Positive whole numbers, status words, fault codes (UInt16, Scale=1).\n" +
              "• 32-Bit Float (Float32 / REAL, 2 Regs) : IEEE-754 floating-point across 2 registers (Float32, Len=2, Scale=1).\n" +
              "• 32-Bit Large Integer (Int32, 2 Regs)  : Counters, kWh energy, encoder positions across 2 registers (Int32, Len=2, Scale=1).\n" +
              "• Digital Bit — 0/1 (Bool)              : Single ON/OFF bit for Coil or DiscreteInput."
            : "⚡ HIZLI VERİ VE ONDALIK SEÇİMİ (YÖNTEM 1)\n" +
              "Veri Tipi, Boyut ve Scale (Ölçek) kutularını tek tek ayarlamak yerine buradan tek seçim yaptığınızda program üçünü birden otomatik ayarlar:\n\n" +
              "• Tam Sayı (±Int16, Scale = 1)            : Ondalıksız tam sayılar (-32768 .. +32767).\n" +
              "• 1 Ondalık — 0.1 (Örn: 245 → 24.5 °C)    : Autonics/Omron sıcaklık cihazları ve 0.1 hassasiyetli sensörler (Int16, Boyut=1, Scale=0.1).\n" +
              "• 2 Ondalık — 0.01 (Örn: 5000 → 50.00 Hz) : İnverter frekansı (50.00 Hz), 0.01 bar basınç sensörleri (UInt16, Boyut=1, Scale=0.01).\n" +
              "• 3 Ondalık — 0.001 (Örn: 1250 → 1.250)   : 3 ondalık haneli hassas ölçümler (Int16, Boyut=1, Scale=0.001).\n" +
              "• Pozitif Tam Sayı (UInt16, 0..65535)     : Negatif olmayan tam sayılar, durum kelimesi, arıza kodu (UInt16, Boyut=1, Scale=1).\n" +
              "• 32-Bit Virgüllü Sayı (Float32, 2 Reg)   : 2 register kaplayan IEEE-754 virgüllü (PLC REAL) ölçümler (Float32, Boyut=2, Scale=1).\n" +
              "• 32-Bit Büyük Tam Sayı (Int32, 2 Reg)    : 2 register kaplayan büyük sayaçlar, kWh, enkoder pozisyonu (Int32, Boyut=2, Scale=1).\n" +
              "• Dijital Bit — 0/1 (Bool)                : Coil veya DiscreteInput için tek bitlik Açık/Kapalı (0/1) durumu.");

        SetTip(InfoBuilderRegTitle, isEn
            ? "➕ 2. ADD / EDIT PARAMETER (REGISTER)\n" +
              "Define each parameter from your device's Modbus Register Map (temperature, frequency, pressure, command bits, alarms) and click '➕ Add to List' or '✏️ Update Selected'."
            : "➕ 2. PARAMETRE (REGISTER) EKLE / DÜZENLE\n" +
              "Cihazın kullanım kılavuzundaki (Modbus Register Tablosu) her bir parametreyi (sıcaklık, frekans, basınç, çalışma komutu, arıza kodu vb.) tanımlayıp sağdaki listeye eklediğiniz veya seçili satırı güncellediğiniz bölümdür.");

        SetTip(InfoBuilderRegName, isEn
            ? "📝 PARAMETER NAME (Required)\n" +
              "• WHAT IS IT? The display name of the register shown in Live Monitor, Trend Chart, and Alarms.\n" +
              "• EXAMPLES:\n" +
              "  - 'Present Temperature (PV)'\n" +
              "  - 'Setpoint Temperature (SV)'\n" +
              "  - 'Output Frequency'\n" +
              "  - 'Run / Stop Command'\n" +
              "  - 'Sensor 1 Pressure'"
            : "📝 PARAMETRE ADI (Zorunlu Alan)\n" +
              "• NEDİR? Canlı izleme tablosunda, trend grafiğinde ve alarmlarda görünecek parametre başlığıdır.\n" +
              "• NE YAZILMALI? Parametrenin neyi ölçtüğünü veya kontrol ettiğini açıkça belirten bir ad yazın.\n" +
              "• ÖRNEKLER:\n" +
              "  - 'Anlık Sıcaklık (PV)'\n" +
              "  - 'Set Değeri (SV)'\n" +
              "  - 'Çıkış Frekansı'\n" +
              "  - 'Çalıştır / Durdur Komutu'\n" +
              "  - 'Sensör 1 Basınç'");

        SetTip(InfoBuilderRegId, isEn
            ? "🔑 SHORT CODE / TECHNICAL ID (id)\n" +
              "• WHAT IS IT? Unique machine-friendly tag ID inside the JSON profile.\n" +
              "• WHAT TO WRITE? You can leave this BLANK (the app auto-generates it from Parameter Name, e.g. 'Output Frequency' -> 'output_frequency'), or write a short snake_case code like 'pv_temp', 'out_freq_hz', 'cmd_run'."
            : "🔑 KISA KOD / TEKNİK ETİKET (ID)\n" +
              "• NEDİR? JSON profilinde parametreyi tekil olarak tanımlayan teknik etiket kodudur ('id').\n" +
              "• NE YAZILMALI? BOŞ BIRAKABİLİRSİNİZ (Program Parametre Adı'ndan otomatik üretir; örn. 'Çıkış Frekansı' -> 'cikis_frekansi').\n" +
              "  Kendiniz yazmak isterseniz boşluksuz küçük harf ve alt çizgi kullanın (Örn: 'pv_temp', 'out_freq', 'cmd_run').");

        SetTip(InfoBuilderRegArea, isEn
            ? "🗂️ MODBUS AREA (WHICH REGISTER TABLE & FUNCTION CODE TO CHOOSE?)\n" +
              "• HoldingRegister (FC 03 Read / FC 06-16 Write — Modicon 4xxxx):\n" +
              "  Most common area! Used for Read/Write setpoints, configuration parameters, control words, and in many devices all measurements.\n\n" +
              "• InputRegister (FC 04 Read-Only — Modicon 3xxxx):\n" +
              "  Used for 16/32-bit Read-Only live sensor measurements (e.g. Autonics TK4S present temperature PV at InputRegister 1000).\n\n" +
              "• Coil (FC 01 Read / FC 05-15 Write — Modicon 0xxxx):\n" +
              "  1-bit (0/1, ON/OFF) digital output relays or command bits (e.g. Motor Start/Stop coil, Alarm Reset coil).\n\n" +
              "• DiscreteInput (FC 02 Read-Only — Modicon 1xxxx):\n" +
              "  1-bit (0/1) Read-Only digital input contacts (e.g. Emergency Stop status, Limit Switch status)."
            : "🗂️ MODBUS BÖLGESİ (HANGİSİ NE İÇİN SEÇİLİR?)\n" +
              "• HoldingRegister (FC 03 Oku / FC 06-16 Yaz — Modicon 4xxxx):\n" +
              "  EN YAYGIN BÖLGEDİR! Hem okunup hem yazılabilen ayar parametreleri (Set değeri, frekans referansı, komut kelimesi) ve çoğu cihazda tüm ölçüm değerleri burada bulunur.\n\n" +
              "• InputRegister (FC 04 Sadece Oku — Modicon 3xxxx):\n" +
              "  Sadece okunabilen (Read-Only) 16/32-bitlik canlı sensör ölçümleri ve analog girişler için seçilir (Örn: Autonics TK4S'de anlık sıcaklık PV değeri InputRegister adres 1000'dedir).\n\n" +
              "• Coil (FC 01 Oku / FC 05-15 Yaz — Modicon 0xxxx):\n" +
              "  1-Bitlik (0 veya 1 / ON-OFF) dijital çıkış röleleri veya tek bitlik çalıştır/durdur komutları için seçilir.\n\n" +
              "• DiscreteInput (FC 02 Sadece Oku — Modicon 1xxxx):\n" +
              "  1-Bitlik (0 veya 1) sadece okunabilen dijital giriş / sensör kontak durumları için seçilir.");

        SetTip(InfoBuilderRegAddr, isEn
            ? "📍 MODBUS ADDRESS (DECIMAL / 0xHEX)\n" +
              "On the Modbus wire, protocol addresses are ALWAYS 0-based (0..65535). Enter according to your device manual:\n\n" +
              "1) Manual gives HEX address (e.g. '0x2000', '0x03E8', '0064H'):\n" +
              "   -> Leave '1-Based (40001)' UNCHECKED and type '0x2000' or '0x03E8' directly (0x03E8 automatically becomes 1000).\n\n" +
              "2) Manual gives 0-Based Decimal address (e.g. '0', '100', '1000'):\n" +
              "   -> Leave '1-Based (40001)' UNCHECKED and type '0', '100', or '1000'.\n\n" +
              "3) Manual gives 1-Based / Modicon address (e.g. '40001', '40101', '30001', '31001'):\n" +
              "   -> Check '1-Based (40001)' on the right and type '40001' or '40101'."
            : "📍 MODBUS ADRESİ (ONLUK DEC / 0xHEX)\n" +
              "Modbus kablosu üzerinde protokol adresleri HER ZAMAN 0-tabanlıdır (0..65535). Cihaz kılavuzunuza göre şu şekilde girin:\n\n" +
              "1) Kılavuzda HEXADECIMAL adres yazıyorsa (Örn: '0x2000', '0x03E8', '0064H'):\n" +
              "   -> Yanındaki '1-Tabanlı (40001)' kutusunu İŞARETLEMEYİN ve doğrudan '0x2000' veya '0x03E8' yazın (Program 0x03E8'i otomatik 1000'e çevirir).\n\n" +
              "2) Kılavuzda 0-Tabanlı Onluk (Decimal 0, 1, 2... veya 1000) yazıyorsa:\n" +
              "   -> '1-Tabanlı (40001)' kutusunu İŞARETLEMEYİN ve doğrudan sayıyı yazın (Örn: 0, 100, 1000).\n\n" +
              "3) Kılavuzda 40001, 40101, 30001, 31001 gibi 1-Tabanlı (Modicon) adres yazıyorsa:\n" +
              "   -> Yanındaki '1-Tabanlı (40001)' kutusunu İŞARETLEYİP kılavuzdaki sayıyı olduğu gibi yazın.");

        SetTip(InfoBuilderOneBased, isEn
            ? "1️⃣ 1-BASED / MODICON ADDRESSING CHECKBOX (40001 / 30001 / 10001 / 00001)\n" +
              "• WHEN TO CHECK THIS?\n" +
              "  Check this box ONLY if your device manual lists addresses starting from 1 or with Modicon prefixes (e.g. 40001, 40101, 30001, 31001, 10001, 00001).\n" +
              "  When checked, the app automatically subtracts the prefix and -1 offset to save the true 0-based wire address:\n" +
              "  - '40001' -> saved as 0-based address '0'\n" +
              "  - '40101' -> saved as 0-based address '100'\n" +
              "  - '31001' -> saved as 0-based address '1000'\n" +
              "• WHEN TO LEAVE UNCHECKED?\n" +
              "  Leave UNCHECKED when entering 0-based addresses (0, 1, 2...) or Hexadecimal addresses (0x2000, 0x03E8)."
            : "1️⃣ 1-TABANLI / MODICON ADRESLEME SEÇENEĞİ (40001 / 30001 / 10001 / 00001)\n" +
              "• NE ZAMAN İŞARETLENİR?\n" +
              "  Cihaz kılavuzunda adresler 0'dan değil de 1'den başlıyorsa veya 40001, 40101, 30001, 31001, 10001 gibi Modicon tablo numarasıyla verilmişse İŞARETLEYİN.\n" +
              "  İşaretlendiğinde program tablo önekini ve -1 farkını otomatik çıkarıp gerçek 0-tabanlı protokol adresine dönüştürür:\n" +
              "  - '40001' yazarsanız -> 0-tabanlı '0' olarak kaydeder\n" +
              "  - '40101' yazarsanız -> 0-tabanlı '100' olarak kaydeder\n" +
              "  - '31001' yazarsanız -> 0-tabanlı '1000' olarak kaydeder\n" +
              "• NE ZAMAN İŞARETLENMEZ?\n" +
              "  Kılavuzdaki adres zaten 0-tabanlıysa (0, 1, 2...) veya Hexadecimal (0x2000, 0x03E8) verilmişse İŞARETLEMEYİN.");

        SetTip(InfoBuilderRegType, isEn
            ? "🔢 DATA TYPE (WHICH ONE TO CHOOSE?)\n" +
              "Each Modbus register is 16 bits (2 bytes). Select the data type matching your manual:\n\n" +
              "• UInt16 (1 Reg, 0 .. 65535)        : Unsigned 16-bit integer. For non-negative values (frequency 0..40000, status word, fault code).\n" +
              "• Int16  (1 Reg, -32768 .. +32767)  : Signed 16-bit integer. Use when value can be negative (e.g. temperature -40.0..+150.0 °C).\n" +
              "• UInt32 (2 Regs, 0 .. 4.29 Billion): Unsigned 32-bit integer across 2 consecutive registers (energy counter kWh, runtime hours).\n" +
              "• Int32  (2 Regs, ±2.14 Billion)    : Signed 32-bit integer across 2 registers (servo encoder position).\n" +
              "• Float32 (2 Regs, IEEE-754 Float)  : 32-bit floating-point decimal number across 2 registers (PLC REAL, power analyzer V/A/kW).\n" +
              "• UInt64 / Int64 / Float64 (4 Regs) : 64-bit numbers spanning 4 consecutive registers.\n" +
              "• Bool   (1 Bit)                    : Single bit (0/1, True/False) for Coil or DiscreteInput.\n" +
              "• AsciiString (1..16+ Regs)         : Text characters (2 ASCII chars per register)."
            : "🔢 VERİ TİPİ (HANGİSİ NE İÇİN SEÇİLİR?)\n" +
              "Her bir Modbus register'ı 16 bittir (2 Bayt = 1 Word). Kılavuza göre uygun veri tipini seçin:\n\n" +
              "• UInt16 (1 Reg, 0 .. 65535)         : 16-Bit İşaretsiz Tam Sayı. Negatif olamayan değerler (Frekans, durum kelimesi, arıza kodu).\n" +
              "• Int16  (1 Reg, -32768 .. +32767)   : 16-Bit İşaretli Tam Sayı. Negatif değer alabilen ölçümler (Örn: -40.0 .. +150.0 °C sıcaklık).\n" +
              "• UInt32 (2 Reg, 0 .. 4.29 Milyar)   : 2 ardışık register kaplayan 32-Bit pozitif tam sayı (Örn: kWh enerji sayacı, çalışma saati).\n" +
              "• Int32  (2 Reg, ±2.14 Milyar)       : 2 ardışık register kaplayan 32-Bit işaretli tam sayı (Örn: Servo enkoder pozisyonu).\n" +
              "• Float32 (2 Reg, IEEE-754 Ondalıklı): 2 ardışık register kaplayan 32-Bit virgüllü sayı (PLC 'REAL' tipi, enerji analizörü V/A/kW).\n" +
              "• UInt64 / Int64 / Float64 (4 Reg)   : 4 ardışık register kaplayan 64-Bit çok büyük sayaç veya çift hassasiyetli (LREAL) sayılar.\n" +
              "• Bool   (1 Bit)                     : Coil veya DiscreteInput bölgelerindeki 1-bitlik (0/1, Açık/Kapalı) durumlar.\n" +
              "• AsciiString (1..16+ Reg)           : Metin alanı (Her 1 register 2 ASCII harf taşır).");

        SetTip(InfoBuilderRegLen, isEn
            ? "📏 REGISTER LENGTH / WORD COUNT (length)\n" +
              "• WHAT IS IT? How many consecutive 16-bit Modbus registers this parameter occupies.\n" +
              "• AUTOMATIC VALUES:\n" +
              "  - '1' : For UInt16, Int16, Bool (16-bit / 1-bit)\n" +
              "  - '2' : For UInt32, Int32, Float32 (32-bit = 2 registers)\n" +
              "  - '4' : For UInt64, Int64, Float64 (64-bit = 4 registers)\n" +
              "  - For 'AsciiString', enter half the character count (e.g. enter '4' for an 8-character string, '8' for 16 characters)."
            : "📏 BOYUT / REGISTER UZUNLUĞU (length)\n" +
              "• NEDİR? Bu parametrenin cihaz belleğinde kaç adet ardışık 16-bitlik Modbus register'ı kapladığıdır.\n" +
              "• HANGİ DEĞER GİRİLİR? (Veri Tipi seçildiğinde otomatik ayarlanır):\n" +
              "  - '1' : UInt16, Int16 ve Bool için (Tek 16-bit register)\n" +
              "  - '2' : UInt32, Int32 ve Float32 için (32-Bit = 2 ardışık register)\n" +
              "  - '4' : UInt64, Int64 ve Float64 için (64-Bit = 4 ardışık register)\n" +
              "  - 'AsciiString' (Metin) seçtiyseniz: Her 1 register 2 harf taşıdığı için harf sayısının yarısını yazın (Örn: 8 harflik seri no için '4' yazın).");

        SetTip(InfoBuilderRegEndian, isEn
            ? "🔄 ENDIAN / BYTE & WORD ORDER (byteOrder) — WHAT IS IT?\n" +
              "Determines how bytes [A B C D] are ordered across registers (especially critical for 2-register 32-bit Float32 / Int32 / UInt32 values):\n\n" +
              "• ABCD (Big-Endian / Standard) :\n" +
              "  First register = High Word (AB), Second register = Low Word (CD).\n" +
              "  Choose for: Omron, Siemens, Autonics, STAUFF, Delta, ABB (~80% of devices).\n\n" +
              "• CDAB (Word-Swapped) :\n" +
              "  First register = Low Word (CD), Second register = High Word (AB).\n" +
              "  Choose for: Carel uChiller, Schneider Electric, Modicon PLCs.\n\n" +
              "• BADC (Byte-Swapped) :\n" +
              "  High and Low bytes swapped inside each 16-bit word (BA DC).\n\n" +
              "• DCBA (Little-Endian) :\n" +
              "  Both words and bytes completely reversed (DC BA).\n\n" +
              "💡 TIP: For 1-register (16-bit UInt16/Int16) parameters, leave as ABCD. If unsure on a 32-bit register, read the address in Live Monitor's '🔬 Multi-Type Live Inspector' to see all 4 Endian orders at once!"
            : "🔄 ENDIAN (BAYT VE KELİME SIRALAMASI) NEDİR? HANGİSİ SEÇİLMELİ?\n" +
              "Özellikle 2 register kaplayan 32-bit (Float32, Int32, UInt32) ve 64-bit verilerde cihazın [A B C D] baytlarını hangi sırayla gönderdiğini belirler:\n\n" +
              "• ABCD (Big-Endian / Standart Modbus) :\n" +
              "  İlk adresteki register Üst Kelime (AB), bir sonraki register Alt Kelimedir (CD).\n" +
              "  HANGİ CİHAZLARDA SEÇİLİR? Omron, Siemens, Autonics, STAUFF, Delta, ABB (cihazların %80'i).\n\n" +
              "• CDAB (Word-Swapped / Kelime Ters) :\n" +
              "  İlk adresteki register Alt Kelime (CD), ikinci register Üst Kelimedir (AB).\n" +
              "  HANGİ CİHAZLARDA SEÇİLİR? Carel uChiller, Schneider Electric, Modicon PLC'lerde 32-bit Float32/Int32 değerler için seçilir.\n\n" +
              "• BADC (Byte-Swapped / Bayt Ters) :\n" +
              "  Her 16-bit register'ın kendi içindeki üst ve alt baytı yer değiştirmiştir (BA DC).\n\n" +
              "• DCBA (Little-Endian / Tam Ters) :\n" +
              "  Hem kelime hem bayt sırası tamamen terstir (DC BA).\n\n" +
              "💡 İPUCU: Tek register'lık (16-bit UInt16/Int16) parametrelerde 'ABCD' bırakılır. 32-bit bir değerin Endian sırasından emin değilseniz Canlı İzleme sağ panelindeki '🔬 Çoklu Veri Tipi Çözümleyici' ile 4 Endian formatını aynı anda görebilirsiniz.");

        SetTip(InfoBuilderRegAccess, isEn
            ? "🔒 ACCESS MODE (access) — WHAT IS IT & WHICH ONE TO CHOOSE?\n" +
              "Controls whether the user is allowed to write values to this register in the Live Monitor table:\n\n" +
              "• ReadOnly (RO — Read Only) :\n" +
              "  Choose for live sensor measurements and status values that cannot be changed externally (e.g. Present Temperature PV, Motor Current, Pressure, Fault Code).\n" +
              "  -> Hides the 'Write Value' box in Live Monitor to prevent accidental writes. (InputRegister and DiscreteInput are always ReadOnly).\n\n" +
              "• ReadWrite (R/W — Read & Write) :\n" +
              "  Choose for setpoints, configuration parameters, and commands that can be both read and modified (e.g. Setpoint SV, Frequency Reference, PID parameters, Run/Stop Command).\n" +
              "  -> Enables the 'Write Value [✓]' input box and button in Live Monitor.\n\n" +
              "• WriteOnly (WO — Write Only) :\n" +
              "  Choose for special command/reset registers that only accept write commands and cannot be polled."
            : "🔒 ERİŞİM TÜRÜ (Access) NEDİR? HANGİSİ SEÇİLMELİ?\n" +
              "Bu parametreye Canlı İzleme ekranından değer yazılıp yazılamayacağını belirler:\n\n" +
              "• ReadOnly (Sadece Okunur — RO) :\n" +
              "  Anlık sıcaklık (PV), motor akımı, basınç, çalışma saati, arıza kodu gibi dışarıdan değiştirilemeyen sensör ve durum değerleri için seçilir.\n" +
              "  -> Canlı İzleme tablosunda bu satırın 'Değer Yaz' kutusunu gizler, yanlışlıkla yazma yapılmasını önler. (InputRegister ve DiscreteInput her zaman ReadOnly'dir).\n\n" +
              "• ReadWrite (Okunur ve Yazılır — R/W) :\n" +
              "  Set değeri (SV), çalışma frekans referansı, PID parametreleri, Çalıştır/Durdur komutu gibi hem okunup hem değiştirilebilen HoldingRegister veya Coil parametreleri için seçilir.\n" +
              "  -> Canlı İzleme tablosunda bu parametrenin yanında 'Değer Yaz [✓]' kutusunu ve gönder butonunu aktif eder.\n\n" +
              "• WriteOnly (Sadece Yazılır — WO) :\n" +
              "  Okuma yapılamayan, yalnızca tek yönlü komut veya reset göndermek için kullanılan özel register'lar için seçilir.");

        SetTip(InfoBuilderRegScale, isEn
            ? "📐 SCALE (MULTIPLIER FACTOR) — WHAT IS IT & WHAT TO WRITE?\n" +
              "Modbus integer registers (UInt16, Int16, Int32) cannot transmit decimal points directly, so devices multiply decimal numbers by 10, 100, or 1000.\n" +
              "The app converts the raw register value to real engineering value using:\n" +
              "   Real Value = (Raw Value × Scale) + Offset\n" +
              "   (And when writing: Raw Value Sent to Device = (Entered Value - Offset) / Scale)\n\n" +
              "• Write '1'     : No scaling needed (e.g. raw 25 means 25, or data type is already Float32).\n" +
              "• Write '0.1'   : Manual says '0.1 °C', 'x10', or '1 decimal place' (e.g. device sends raw 245 -> 245 × 0.1 = 24.5 °C; when you write 24.5, app sends 245).\n" +
              "• Write '0.01'  : Manual says '0.01 Hz', '0.01 bar', 'x100', or '2 decimal places' (e.g. inverter sends raw 5000 -> 5000 × 0.01 = 50.00 Hz).\n" +
              "• Write '0.001' : Manual says '0.001' or '3 decimal places' (e.g. raw 1250 -> 1.250).\n" +
              "• Write '10'    : Manual says '1 unit = 10 RPM' (e.g. raw 150 -> 1500 RPM)."
            : "📐 SCALE (ÖLÇEK ÇARPANI) NEDİR? NEDEN VE NE YAZILMALI?\n" +
              "Modbus tam sayı register'larında (UInt16, Int16, Int32) virgül/ondalık nokta doğrudan gönderilemediği için cihazlar virgüllü sayıları 10, 100 veya 1000 ile çarparak tam sayı olarak gönderir.\n" +
              "Program okunan ham değeri şu formülle gerçek değere çevirir:\n" +
              "   Gerçek Değer = (Okunan Ham Değer × Scale) + Ofset\n" +
              "   (Siz değer yazarken de tersini yapar: Cihaza Gönderilen Ham Değer = (Yazdığınız Değer - Ofset) / Scale)\n\n" +
              "• '1' yazın     : Bölme/çarpma yoksa veya veri tipi zaten Float32 ise '1' yazılır (Örn: Ham 25 -> Gerçek 25).\n" +
              "• '0.1' yazın   : Kılavuzda '0.1 °C', '0.1 bar', 'x10' veya '1 ondalık hane' diyorsa '0.1' yazılır.\n" +
              "                  (Örn: Cihazdan ham 245 gelir -> 245 × 0.1 = 24.5 °C görünür; siz 24.5 yazdığınızda cihaza 245 gönderilir).\n" +
              "• '0.01' yazın  : Kılavuzda '0.01 Hz', '0.01 bar', 'x100' veya '2 ondalık hane' diyorsa '0.01' yazılır.\n" +
              "                  (Örn: İnverterden ham 5000 gelir -> 5000 × 0.01 = 50.00 Hz görünür).\n" +
              "• '0.001' yazın : Kılavuzda '0.001' veya '3 ondalık hane' diyorsa '0.001' yazılır (Örn: Ham 1250 -> 1.250).\n" +
              "• '10' yazın    : Cihaz değeri 10'a bölerek gönderiyorsa (Örn: 1 birim = 10 RPM ise) '10' yazılır.");

        SetTip(InfoBuilderRegOffset, isEn
            ? "➕ OFFSET (ZERO SHIFT) — WHAT IS IT & WHAT TO WRITE?\n" +
              "• WHAT IS IT? Constant value added AFTER multiplying by Scale: Real Value = (Raw × Scale) + Offset.\n" +
              "• WHAT TO WRITE?\n" +
              "  - Write '0'   : 99% of industrial devices have no offset; keep this as '0'.\n" +
              "  - Write '-40' : Use only for shifted-zero sensors where raw 0 represents a non-zero starting point (e.g. if raw 0..1000 represents -40.0..+60.0 °C, set Scale = 0.1 and Offset = -40)."
            : "➕ OFSET (SIFIR KAYDIRMA DEĞERİ) NEDİR? NE YAZILMALI?\n" +
              "• NEDİR? Ham değer Scale ile çarpıldıktan sonra eklenen sabit kaydırma sayısıdır:\n" +
              "  Gerçek Değer = (Ham Değer × Scale) + Ofset\n" +
              "• NE YAZILMALI?\n" +
              "  - '0' yazın   : Endüstriyel cihazların %99'unda ofset yoktur; bu kutuyu '0' olarak bırakın.\n" +
              "  - '-40' vb.   : Yalnızca ham '0' değerinin sıfırdan farklı bir başlangıç noktasına karşılık geldiği özel sensörlerde kullanılır\n" +
              "                  (Örn: 0..1000 arası ham değer -40.0..+60.0 °C aralığını temsil ediyorsa Scale = 0.1, Ofset = -40 yazılır).");

        SetTip(InfoBuilderRegUnit, isEn
            ? "🌡️ UNIT (ENGINEERING UNIT) — WHAT IS IT & WHAT TO WRITE?\n" +
              "• WHAT IS IT? Measurement unit label displayed next to the value in Live Monitor, Trend Chart, and Logs.\n" +
              "• EXAMPLES:\n" +
              "  - Temperature : '°C', '°F', 'K'\n" +
              "  - Pressure    : 'bar', 'mbar', 'PSI', 'MPa', 'kPa'\n" +
              "  - Electrical  : 'Hz', 'V', 'mV', 'A', 'mA', 'kW', 'W', 'kWh', 'cosφ'\n" +
              "  - Mechanical  : 'RPM', '%', 'kg', 'g', 'mm', 'L/min', 'm³/h', 's', 'ms'\n" +
              "  (Leave blank for status words, bitmasks, or command registers)."
            : "🌡️ BİRİM (MÜHENDİSLİK ÖLÇÜ BİRİMİ) NEDİR? NE YAZILMALI?\n" +
              "• NEDİR? Canlı İzleme tablosunda, Trend Grafiğinde ve kayıtlarda okunan sayının yanında gösterilecek ölçü birimi etiketidir.\n" +
              "• ÖRNEKLER:\n" +
              "  - Sıcaklık  : '°C', '°F', 'K'\n" +
              "  - Basınç    : 'bar', 'mbar', 'PSI', 'MPa', 'kPa'\n" +
              "  - Elektrik  : 'Hz', 'V', 'mV', 'A', 'mA', 'kW', 'W', 'kWh'\n" +
              "  - Mekanik   : 'RPM', '%', 'kg', 'g', 'mm', 'L/dk', 'm³/h', 'sn', 'ms'\n" +
              "  (Durum kelimesi, arıza kodu veya çalıştır/durdur komutlarında BOŞ bırakabilirsiniz).");

        SetTip(InfoBuilderRegAlarmLow, isEn
            ? "🔉 LOW ALARM LIMIT (alarmLow — Optional)\n" +
              "• WHAT IS IT? Minimum safe threshold in real (scaled) engineering units.\n" +
              "  If the live reading drops below this value, the row highlights and logs a Low Alarm in '🔔 Alarms & System Log'.\n" +
              "• WHAT TO WRITE? E.g. '2.0' for chiller water freeze protection (2.0 °C), or '1.5' bar for low pressure. Leave BLANK if no low alarm is needed."
            : "🔉 ALT ALARM LİMİTİ (alarmLow — İsteğe Bağlı)\n" +
              "• NEDİR? Ölçeklenmiş gerçek mühendislik biriminde (örn. °C, bar, V) izin verilen en düşük güvenlik sınırıdır.\n" +
              "  Canlı izlemede okunan değer bu sınırın ALTINA düşerse satır otomatik renklendirilir ve '🔔 Alarmlar ve Günlük' sekmesine Alt Alarm kaydı düşer.\n" +
              "• NE YAZILMALI? Örn: Soğutma suyu donma uyarısı için '2.0' (°C) veya düşük basınç için '1.5' (bar). Alarm istemiyorsanız BOŞ bırakın.");

        SetTip(InfoBuilderRegAlarmHigh, isEn
            ? "🔊 HIGH ALARM LIMIT (alarmHigh — Optional)\n" +
              "• WHAT IS IT? Maximum safe threshold in real (scaled) engineering units.\n" +
              "  If the live reading exceeds this value, the row highlights in red and logs a High Alarm in '🔔 Alarms & System Log'.\n" +
              "• WHAT TO WRITE? E.g. '85.0' for over-temperature warning (85.0 °C), or '250.0' bar for over-pressure. Leave BLANK if no high alarm is needed."
            : "🔊 ÜST ALARM LİMİTİ (alarmHigh — İsteğe Bağlı)\n" +
              "• NEDİR? Ölçeklenmiş gerçek mühendislik biriminde (örn. °C, bar, A) izin verilen en yüksek güvenlik sınırıdır.\n" +
              "  Canlı izlemede okunan değer bu sınırın ÜZERİNE çıkarsa satır kırmızı yanar ve '🔔 Alarmlar ve Günlük' sekmesine Üst Alarm kaydı düşer.\n" +
              "• NE YAZILMALI? Örn: Aşırı ısınma uyarısı için '85.0' (°C) veya yüksek basınç için '250.0' (bar). Alarm istemiyorsanız BOŞ bırakın.");

        SetTip(InfoBuilderRegBits, isEn
            ? "🎛️ BIT LABELS (STATUS WORD / CONTROL WORD / FAULT BITMAP)\n" +
              "• WHAT IS IT? Defines the meaning of individual bits (Bit 0 .. Bit 15) inside a 16-bit Status Word, Control Word, or Alarm Bitmap register.\n" +
              "  During live monitoring, active bits (Bit=1) are decoded by name in the 'Bit / Status' column.\n" +
              "• HOW TO WRITE? Enter 'BitIndex:Label' pairs separated by commas (leave blank for normal numeric registers).\n" +
              "• EXAMPLE:\n" +
              "  0:Run, 1:Forward, 2:Reverse, 3:Fault, 4:Warning, 7:RemoteReady"
            : "🎛️ BİT ETİKETLERİ (DURUM KELİMESİ / KONTROL KELİMESİ / ARIZA BİTLERİ)\n" +
              "• NEDİR? 16-bitlik bir Durum Kelimesi (Status Word), Kontrol Kelimesi (Control Word) veya Arıza Bit Maskesi register'ındaki her bir bitin (Bit 0 .. Bit 15) ne anlama geldiğini tanımlar.\n" +
              "  Canlı izlemede hangi bit '1' (ON) olursa tabloda o bitin etiketi otomatik olarak gösterilir.\n" +
              "• NASIL YAZILMALI? 'BitNo:Açıklama' şeklinde virgülle ayırarak yazın (Normal sıcaklık/frekans gibi sayısal ölçümlerde BOŞ bırakılır).\n" +
              "• ÖRNEK:\n" +
              "  0:Çalışıyor (Run), 1:İleri Yön, 2:Geri Yön, 3:Arıza (Fault), 4:Uyarı (Alarm), 7:Uzaktan Hazır");

        SetTip(InfoBuilderRegDesc, isEn
            ? "💬 PARAMETER DESCRIPTION / MANUAL NOTES\n" +
              "• WHAT IS IT? Helpful note shown when hovering over the row in Live Monitor and inside the '📌 Selected Parameter Details' card.\n" +
              "• WHAT TO WRITE? Allowed range, command value meanings, or manual reference page.\n" +
              "• EXAMPLES:\n" +
              "  - '0 = Stop, 1 = Forward Run, 2 = Reverse Run, 4 = Fault Reset'\n" +
              "  - 'Frequency setpoint (0.00 to 400.00 Hz)'"
            : "💬 PARAMETRE AÇIKLAMASI / KILAVUZ NOTU\n" +
              "• NEDİR? Canlı izleme tablosunda satırın üzerine gelindiğinde ve sağdaki '📌 Seçili Parametre Detayı' kartında gösterilecek yardımcı açıklamadır.\n" +
              "• NE YAZILMALI? Yazılabilecek değer aralığı, komut sayılarının ne anlama geldiği veya kılavuz notu yazılır.\n" +
              "• ÖRNEKLER:\n" +
              "  - '0 = Durdur (Stop), 1 = İleri Çalıştır (Fwd), 2 = Geri Çalıştır (Rev), 4 = Hata Reset'\n" +
              "  - 'Çalışma frekans set değeri (0.00 - 400.00 Hz arası)'");

        SetTip(InfoBuilderRegActions, isEn
            ? "➕ ADD / ✏️ UPDATE / 🗑 DELETE PARAMETER BUTTONS\n" +
              "• '➕ Add to List'     : Appends the parameter entered in the form above as a new row to the table on the right and auto-advances the address.\n" +
              "• '✏️ Update Selected' : When you click any row in the table on the right, its values load into this form; edit them and click Update.\n" +
              "• '🗑 Delete Selected' : Removes the currently selected row from the table."
            : "➕ LİSTEYE EKLE / ✏️ SEÇİLİYİ GÜNCELLE / 🗑 SEÇİLİYİ SİL BUTONLARI\n" +
              "• '➕ Listeye Ekle'     : Yukarıdaki formda doldurduğunuz parametreyi sağdaki tabloya yeni satır olarak ekler ve adresi bir sonraki boş register'a otomatik ilerletir.\n" +
              "• '✏️ Seçiliyi Güncelle': Sağdaki tablodan herhangi bir satıra tıkladığınızda bilgileri sol forma yüklenir; değişiklik yapıp bu butona basarak satırı güncelleyebilirsiniz.\n" +
              "• '🗑 Seçiliyi Sil'     : Sağdaki tabloda seçili olan parametre satırını listeden siler.");

        SetTip(InfoBuilderRightToolbar, isEn
            ? "💾 PROFILE TABLE & SAVE / EXPORT TOOLBAR\n" +
              "• '📄 New Blank Profile'                : Resets the form and table to start a brand-new profile from scratch.\n" +
              "• '📥 Load Active Profile to Edit'      : Loads the currently selected profile from the library into this editor so you can inspect, add, or edit registers.\n" +
              "• '⬆️ Up / ⬇️ Down'                     : Reorders the selected parameter row in the table.\n" +
              "• '✅ Save to Library & Load'           : Saves the profile as 'profiles/<profileId>.json' in the exact standard JSON schema, refreshes the dropdown list, and loads it into Live Monitor.\n" +
              "• '💾 Save As (.json)'                  : Exports the profile to any folder as .json, .yaml, or .csv."
            : "💾 PROFİL TABLOSU VE KAYIT / DIŞA AKTARMA ARAÇ ÇUBUĞU\n" +
              "• '📄 Yeni Boş Profil'                          : Formu ve tabloyu sıfırlayarak yeni bir boş cihaz profili başlatır.\n" +
              "• '📥 Aktif Profili Düzenlemeye Al'             : Kütüphanede seçili olan mevcut bir cihaz profilini tüm register'larıyla birlikte bu tabloya yükler; mevcut profili düzenlemek için kullanılır.\n" +
              "• '⬆️ Yukarı / ⬇️ Aşağı'                        : Seçili parametrenin tablodaki sırasını değiştirir.\n" +
              "• '✅ Kütüphaneye Kaydet & Canlı İzlemeye Yükle': Profili standart JSON formatında 'profiles/<Profil_ID>.json' olarak kaydeder, profil listesini yeniler ve anında Canlı İzleme ekranına uygular.\n" +
              "• '💾 Farklı Kaydet (.json)'                    : Profili istediğiniz klasöre .json, .yaml veya .csv olarak dışa aktarır.");
    }

    private static void SetTip(FrameworkElement? element, string tooltip)
    {
        if (element is null) return;
        element.ToolTip = tooltip;
        ToolTipService.SetInitialShowDelay(element, 120);
        ToolTipService.SetShowDuration(element, 60000);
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
