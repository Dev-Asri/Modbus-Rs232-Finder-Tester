using System.Windows;
using Microsoft.Win32;
using ModbusStudio.UI.ViewModels;

namespace ModbusStudio.UI.Views;

public partial class ImportWizardWindow : Window
{
    public ImportWizardViewModel ViewModel { get; }

    public ImportWizardWindow(ImportWizardViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = viewModel;
    }

    private async void BrowseFile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "CSV veya Excel Dosyası Seç",
            Filter = "Desteklenen Dosyalar (*.csv;*.xlsx;*.xlsm)|*.csv;*.xlsx;*.xlsm|CSV Dosyaları (*.csv)|*.csv|Excel Dosyaları (*.xlsx;*.xlsm)|*.xlsx;*.xlsm"
        };

        if (dialog.ShowDialog(this) == true)
            await ViewModel.LoadFileAsync(dialog.FileName);
    }

    private void ImportAndApply_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.BuildProfileCommand.Execute(null);
        if (ViewModel.ResultingProfile is not null)
        {
            DialogResult = true;
            Close();
        }
        else
        {
            MessageBox.Show(ViewModel.StatusMessage, "İçe Aktarma", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
