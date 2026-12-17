using lab4_4.Request;

namespace lab4_4.Entity;

/// <summary>Вікно оцінювання ліків: вибір оцінки 1–5 і відправлення на сервер.</summary>
public class RateViewModel : BindableBase
{
    private int _score = 5;
    private string _statusText = "";
    private bool _isBusy;

    public RateViewModel(MedicineInfo medicine)
    {
        Medicine = medicine;
    }

    public MedicineInfo Medicine { get; }
    public int[] Scores { get; } = { 1, 2, 3, 4, 5 };

    public int Score
    {
        get => _score;
        set => Set(ref _score, value);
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

    public async Task RateAsync()
    {
        IsBusy = true;
        try
        {
            var r = await RateMedicineRequest.Send(Medicine.Id, Score);
            StatusText = $"Дякуємо за оцінку! Середня оцінка: {r.Rating:0.0} (голосів: {r.Votes}).";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
