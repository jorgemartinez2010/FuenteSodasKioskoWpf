using System.Windows.Controls;
using System.Windows.Input;
using FuenteSodasKioskoWpf.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FuenteSodasKioskoWpf.Views;

public partial class WelcomeView : UserControl
{
    public WelcomeView() => InitializeComponent();

    // Esquina oculta: tras varios toques pide PIN para salir del kiosko.
    //private void EsquinaOculta_Click(object sender, MouseButtonEventArgs e)
    //    => App.Services.GetRequiredService<KioskService>().RegistrarTapEsquina();
}
