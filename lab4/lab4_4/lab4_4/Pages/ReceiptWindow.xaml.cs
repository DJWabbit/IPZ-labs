using System.Windows;
using lab4_4.Entity;

namespace lab4_4;

public partial class ReceiptWindow : Window
{
    public ReceiptWindow(ReceiptInfo receipt)
    {
        InitializeComponent();
        DataContext = receipt;
    }

    private void CloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
