using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using ModbusStudio.Core.Interfaces;
using ModbusStudio.Discovery;
using ModbusStudio.Persistence;
using ModbusStudio.Simulator;
using ModbusStudio.UI.ViewModels;

namespace ModbusStudio.UI;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            LogCrash(args.Exception);
            MessageBox.Show($"Beklenmeyen bir hata oluştu:\n{args.Exception.Message}", "Modbus RS232 Finder & Tester Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
                LogCrash(ex);
        };

        var services = new ServiceCollection();
        services.AddSingleton<IDeviceProfileRepository, DeviceProfileRepository>();
        services.AddSingleton<TabularProfileImporter>();
        services.AddSingleton<DataLoggerService>();
        services.AddSingleton<AlarmManager>();
        services.AddSingleton<DeviceIdReader>();
        services.AddSingleton<SunSpecScanner>();
        services.AddSingleton<AddressScanner>();
        services.AddSingleton<ConnectionAutoDiscoverer>();
        services.AddSingleton<BuiltInModbusSlave>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();
        MainWindow mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }

    private static void LogCrash(Exception ex)
    {
        try
        {
            string logDir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logDir);
            File.AppendAllText(
                Path.Combine(logDir, "app_errors.log"),
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
            // Ignore logging failures
        }
    }
}
