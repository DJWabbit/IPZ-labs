using System.Windows;
using System.Windows.Controls;
using lab4_4.Entity;
using lab4_4.Infrastructure;
using lab4_4.Request;

namespace lab4_4;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await _vm.LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "завантажити каталог ліків", this);
        }
    }

    private async void SearchClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await _vm.SearchAsync();
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "виконати пошук", this);
        }
    }

    private async void AddToCartClick(object sender, RoutedEventArgs e)
    {
        try
        {
            if (((Button)sender).DataContext is MedicineInfo medicine) await _vm.AddToCartAsync(medicine);
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "додати ліки в кошик", this);
        }
    }

    private async void RateClick(object sender, RoutedEventArgs e)
    {
        try
        {
            if (((Button)sender).DataContext is not MedicineInfo medicine) return;
            new RateMedicineWindow(medicine) { Owner = this }.ShowDialog();
            await _vm.SearchAsync();    // рейтинг міг змінитися
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "оцінити ліки", this);
        }
    }

    private async void CartClick(object sender, RoutedEventArgs e)
    {
        try
        {
            new CartWindow { Owner = this }.ShowDialog();
            _vm.RefreshPoints();
            await _vm.SearchAsync();        // позначки «у кошику» могли змінитися
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "відкрити кошик", this);
        }
    }

    private async void LogoutClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await LogoutRequest.Send();
        }
        catch (Exception ex)
        {
            // сервер недоступний або сесія вже завершилась – на клієнті виходимо в будь-якому разі
            if (ex is not ApiException) ErrorHelper.Show(ex, "повідомити сервер про вихід", this);
        }

        WindowNavigator.ToLogin();
    }
}
