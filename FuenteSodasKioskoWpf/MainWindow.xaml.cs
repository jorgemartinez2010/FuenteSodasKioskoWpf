using System.ComponentModel;
using System.Windows;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.ViewModels;

namespace FuenteSodasKioskoWpf;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow(MainViewModel vm)
    {
        InitializeComponent();
        DataContext = _vm = vm;

        AplicarModoKiosko();

        Loaded += (s, e) => _vm.Start();
        //Closing += OnClosing;
    }

    private void AplicarModoKiosko()
    {
        if (KioskConfig.PantallaCompleta)
        {
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            WindowState = WindowState.Maximized;
            Topmost = true;
        }
        else
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
    }

    //private void OnClosing(object? sender, CancelEventArgs e)
    //{
    //    // Mientras esté bloqueado y no se haya autorizado salida (PIN), se cancela el cierre.
    //    if (KioskConfig.BloquearSalida && !KioskConfig.SalidaAutorizada)
    //        e.Cancel = true;
    //}
    public void MostrarOverlay()
    {
        ModalOverlay.Visibility = Visibility.Visible;
    }

    public void OcultarOverlay()
    {
        ModalOverlay.Visibility = Visibility.Collapsed;
    }

}
