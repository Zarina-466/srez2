using srez2.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace srez2.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private object? _currentPage;

    public event PropertyChangedEventHandler? PropertyChanged;

    public object? CurrentPage
    {
        get => _currentPage;
        set
        {
            _currentPage = value;
            OnPropertyChanged();
        }
    }

    public ICommand ShowDevicesCommand { get; }
    public ICommand ShowCategoriesCommand { get; }
    public ICommand ShowCalculatorCommand { get; }

    public MainWindowViewModel()
    {
        ShowDevicesCommand = new RelayCommand(ShowDevices);
        ShowCategoriesCommand = new RelayCommand(ShowCategories);
        ShowCalculatorCommand = new RelayCommand(ShowCalculator);

        ShowDevices();
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

   
    public void ShowDevices()
    {
        CurrentPage = new DevicesPage();
    }

    public void ShowCategories()
    {
        CurrentPage = new CategoriesPage();
    }

    public void ShowCalculator()
    {
        CurrentPage = new CalculatorPage();
    }
}