using System.Windows;

namespace FuenteSodasKioskoWpf.Views;

public partial class PinDialog : Window
{
    public string Pin => Pwd.Password;

    public PinDialog()
    {
        InitializeComponent();
        Loaded += (s, e) => Pwd.Focus();
    }

    private void Salir_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}
