using srez2.Data;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace srez2.ViewModels;

public class CategoriesViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Category> Categories { get; set; } = new();
    public Category? SelectedCategory { get; set; }

    // Команды для кнопок
    public ICommand AddCategoryCommand { get; }
    public ICommand EditCategoryCommand { get; }
    public ICommand DeleteCategoryCommand { get; }

    public CategoriesViewModel()
    {
        // Инициализация команд
        AddCategoryCommand = new RelayCommand(AddCategory);
        EditCategoryCommand = new RelayCommand(EditCategory, CanEditDelete);
        DeleteCategoryCommand = new RelayCommand(DeleteCategory, CanEditDelete);

        // Тестовые данные
        LoadTestData();
    }

    private void LoadTestData()
    {
        Categories.Add(new Category
        {
            Id = 1,
            Name = "Безопасность"
            // Description убрано
        });

        Categories.Add(new Category
        {
            Id = 2,
            Name = "Климат-контроль"
        });

        Categories.Add(new Category
        {
            Id = 3,
            Name = "Освещение"
        });

        Categories.Add(new Category
        {
            Id = 4,
            Name = "Энергосбережение"
        });
    }

    private bool CanEditDelete() => SelectedCategory != null;

    private void AddCategory()
    {
        var newCategory = new Category
        {
            Id = Categories.Count + 1,
            Name = "Новая категория"
            // Description убрано
        };
        Categories.Add(newCategory);
    }

    private void EditCategory()
    {
        if (SelectedCategory == null) return;
        SelectedCategory.Name += " (изм.)";
        OnPropertyChanged(nameof(Categories));
    }

    private void DeleteCategory()
    {
        if (SelectedCategory == null) return;
        Categories.Remove(SelectedCategory);
        SelectedCategory = null;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}