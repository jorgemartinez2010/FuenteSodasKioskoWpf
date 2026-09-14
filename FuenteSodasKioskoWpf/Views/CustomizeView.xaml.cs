using System.Windows;

namespace FuenteSodasKioskoWpf.Views;

public partial class CustomizeView : Window
{
    public CustomizeView() => InitializeComponent();

    private void Regresar_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
