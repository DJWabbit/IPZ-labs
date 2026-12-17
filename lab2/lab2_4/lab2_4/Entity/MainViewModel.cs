using System.Collections.ObjectModel;
using lab2_4.Request;

namespace lab2_4.Entity;

/// <summary>Головне вікно: каталог ліків, пошук за назвою і категорією, додавання в кошик.</summary>
public class MainViewModel : BindableBase
{
    private CategoryInfo _selectedCategory;
    private string _query = "";
    private string _statusText = "";
    private bool _isBusy;
    private MedicineInfo? _selectedMedicine;

    public MainViewModel()
    {
        _selectedCategory = new CategoryInfo { Id = 0, Name = "Усі категорії" };
        Categories.Add(_selectedCategory);
    }

    public ObservableCollection<CategoryInfo> Categories { get; } = new();
    public ObservableCollection<MedicineInfo> Medicines { get; } = new();

    public string UserName => AppSession.Login;
    public string PointsText => $"Бали: {AppSession.Points}";

    public CategoryInfo SelectedCategory
    {
        get => _selectedCategory;
        set => Set(ref _selectedCategory, value);
    }

    public string Query
    {
        get => _query;
        set => Set(ref _query, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => Set(ref _statusText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (Set(ref _isBusy, value)) OnPropertyChanged(nameof(IsIdle));
        }
    }

    public bool IsIdle => !IsBusy;

    public MedicineInfo? SelectedMedicine
    {
        get => _selectedMedicine;
        set => Set(ref _selectedMedicine, value);
    }

    public void RefreshPoints() => OnPropertyChanged(nameof(PointsText));

    /// <summary>Перший показ вікна: категорії + весь каталог.</summary>
    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var result = await CategoriesRequest.Send();
            foreach (var c in result.Categories) Categories.Add(c);
        }
        finally
        {
            IsBusy = false;
        }

        await SearchAsync();
    }

    /// <summary>Пошук за частиною назви й вибраною категорією.</summary>
    public async Task SearchAsync()
    {
        IsBusy = true;
        try
        {
            var result = await MedicinesRequest.Send(Query.Trim(), SelectedCategory.Id);
            Medicines.Clear();
            foreach (var m in result.Medicines) Medicines.Add(m);
            StatusText = result.Total == 0 ? "Ліків за цією умовою не знайдено." : $"Знайдено ліків: {result.Total}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task AddToCartAsync(MedicineInfo medicine)
    {
        IsBusy = true;
        try
        {
            await AddToCartRequest.Send(medicine.Id);
        }
        finally
        {
            IsBusy = false;
        }

        await SearchAsync();
        StatusText = $"«{medicine.Name}» додано в кошик.";
    }
}
