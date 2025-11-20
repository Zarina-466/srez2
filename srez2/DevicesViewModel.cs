using srez2.Data;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace srez2.ViewModels;

public class DevicesViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Device> Devices { get; set; } = new();
    public Device? SelectedDevice { get; set; }

    // Команды для кнопок
    public ICommand AddDeviceCommand { get; }
    public ICommand EditDeviceCommand { get; }
    public ICommand DeleteDeviceCommand { get; }

    public DevicesViewModel()
    {
        // Инициализация команд
        AddDeviceCommand = new RelayCommand(AddDevice);
        EditDeviceCommand = new RelayCommand(EditDevice, CanEditDelete);
        DeleteDeviceCommand = new RelayCommand(DeleteDevice, CanEditDelete);

        // Тестовые данные
        LoadTestData();
    }

    private void LoadTestData()
    {
        Devices.Add(new Device
        {
            Id = 1,
            Name = "Умная камера наблюдения",
            SerialNumber = "CAM-001-2024",
            Category = new Category { Name = "Безопасность" },
            Manufacturer = "SmartEye",
            Model = "SE-200",
            RetailPrice = 7500.00m,
            Status = "На складе"
        });

        Devices.Add(new Device
        {
            Id = 2,
            Name = "Умный термостат",
            SerialNumber = "THERM-SMART-01",
            Category = new Category { Name = "Климат-контроль" },
            Manufacturer = "ClimatePro",
            Model = "CP-T100",
            RetailPrice = 5800.00m,
            Status = "На складе"
        });

        Devices.Add(new Device
        {
            Id = 3,
            Name = "Умная лампа RGB",
            SerialNumber = "BULB-RGB-001",
            Category = new Category { Name = "Освещение" },
            Manufacturer = "LightSmart",
            Model = "LS-RGB50",
            RetailPrice = 3200.00m,
            Status = "Установлено"
        });
    }

    private bool CanEditDelete() => SelectedDevice != null;

    private void AddDevice()
    {
        // Временная реализация - в реальном приложении открыть диалог
        var newDevice = new Device
        {
            Id = Devices.Count + 1,
            Name = "Новое устройство",
            SerialNumber = $"NEW-{Devices.Count + 1}",
            Category = new Category { Name = "Новая категория" },
            Manufacturer = "Производитель",
            Model = "Модель",
            RetailPrice = 1000.00m,
            Status = "На складе"
        };
        Devices.Add(newDevice);
    }

    private void EditDevice()
    {
        if (SelectedDevice == null) return;

        // Временная реализация - в реальном приложении открыть диалог редактирования
        SelectedDevice.Name += " (изм.)";
        OnPropertyChanged(nameof(Devices));
    }

    private void DeleteDevice()
    {
        if (SelectedDevice == null) return;

        Devices.Remove(SelectedDevice);
        SelectedDevice = null;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}