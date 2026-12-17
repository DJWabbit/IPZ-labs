using System.Windows;
using lab2_4.Entity;
using lab2_4.Infrastructure;

namespace lab2_4;

public partial class RateMedicineWindow : Window
{
    private readonly RateViewModel _vm;

    public RateMedicineWindow(MedicineInfo medicine)
    {
        InitializeComponent();
        _vm = new RateViewModel(medicine);
        DataContext = _vm;
    }

    private async void RateClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await _vm.RateAsync();
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "надіслати оцінку", this);
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
