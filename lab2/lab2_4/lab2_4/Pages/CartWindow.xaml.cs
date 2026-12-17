using System.Windows;
using System.Windows.Controls;
using lab2_4.Entity;
using lab2_4.Infrastructure;

namespace lab2_4;

public partial class CartWindow : Window
{
    private readonly CartViewModel _vm = new();

    public CartWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        Loaded += CartWindow_Loaded;
    }

    private async void CartWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await _vm.LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "завантажити кошик", this);
        }
    }

    private async void RemoveClick(object sender, RoutedEventArgs e)
    {
        try
        {
            if (((Button)sender).DataContext is CartItemInfo item) await _vm.RemoveAsync(item);
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "видалити ліки з кошика", this);
        }
    }

    private async void ReceiptClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var receipt = await _vm.CheckoutAsync();
            new ReceiptWindow(receipt) { Owner = this }.ShowDialog();
            Close();
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "отримати чек", this);
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
