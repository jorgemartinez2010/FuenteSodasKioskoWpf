using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.ViewModels;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace FuenteSodasKioskoWpf;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly IBarcodeScannerService _barcodeService;

    public MainWindow(MainViewModel vm, IBarcodeScannerService barcodeService)
    {
        InitializeComponent();
        DataContext = _vm = vm;

        //AplicarModoKiosko();

        Loaded += (s, e) => _vm.Start();

        _barcodeService = barcodeService;

        PreviewTextInput += (s, e) => _barcodeService.HandleTextInput(e.Text);
        PreviewKeyDown += (s, e) =>
        {
            if (e.Key == Key.Enter) _barcodeService.HandleEnter();
        };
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
