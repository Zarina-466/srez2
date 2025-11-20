using Avalonia.Controls;
using Avalonia.Interactivity;
using srez2.ViewModels;

namespace srez2.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnDevicesClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
            vm.ShowDevices();
    }

    private void OnCategoriesClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
            vm.ShowCategories();
    }

    private void OnCalculatorClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
            vm.ShowCalculator();
    }
}