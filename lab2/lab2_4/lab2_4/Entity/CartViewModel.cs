using System.Collections.ObjectModel;
using lab2_4.Request;

namespace lab2_4.Entity;

/// <summary>Кошик: список ліків, сума, видалення, отримання чека.</summary>
public class CartViewModel : BindableBase
{
    private double _total;
    private string _statusText = "";
    private bool _isBusy;

    public ObservableCollection<CartItemInfo> Items { get; } = new();

    public string TotalText => $"Разом: {_total:0.00} грн";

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

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            Show(await CartRequest.Send());
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task RemoveAsync(CartItemInfo item)
    {
        IsBusy = true;
        try
        {
            await RemoveFromCartRequest.Send(item.MedicineId);
            Show(await CartRequest.Send());
            StatusText = $"«{item.Name}» видалено з кошика.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Оформлення покупки: сервер повертає чек, бали оновлюються, кошик стає порожнім.</summary>
    public async Task<ReceiptInfo> CheckoutAsync()
    {
        IsBusy = true;
        try
        {
            var receipt = await ReceiptRequest.Send();
            AppSession.Points = receipt.Points;
            Items.Clear();
            _total = 0;
            OnPropertyChanged(nameof(TotalText));
            return receipt;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void Show(CartInfo cart)
    {
        Items.Clear();
        foreach (var i in cart.Items) Items.Add(i);
        _total = cart.Total;
        OnPropertyChanged(nameof(TotalText));
        StatusText = cart.Items.Count == 0 ? "Кошик порожній." : $"Ліків у кошику: {cart.Items.Count}";
    }
}
