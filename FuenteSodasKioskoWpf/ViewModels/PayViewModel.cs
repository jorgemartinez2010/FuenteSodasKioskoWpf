using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.Views;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class PayViewModel : BaseViewModel
{
    private readonly CartService _carrito;
    private readonly NavigationService _nav;
    private readonly IXMLService _xmlService;
    private readonly BackgroundService _background;
    [ObservableProperty] bool _mostrarContenido = true;
    [ObservableProperty] private ImageBrush? _backgroundImage;
    private (int RequestID, int ResponseCode) result;
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TarjetaLeyCommand))]
    [NotifyCanExecuteChangedFor(nameof(EfectivoCommand))]
    [NotifyCanExecuteChangedFor(nameof(TarjetaCommand))]
    private bool _isBusy = false;
    private bool PuedeEjecutar() => !IsBusy;

    public ObservableCollection<LineaPedido> Lineas => _carrito.Lineas;
    public string TotalTexto => _carrito.Total.ToString("C2");

    public PayViewModel(CartService carrito, NavigationService nav, BackgroundService background, IXMLService xmlService)
    {
        _carrito = carrito;
        _nav = nav;
        _background = background;
        _xmlService = xmlService;
        BackgroundImage = _background.GetBackgroundBrushWindows(nameof(PayView));
    }

    [RelayCommand(CanExecute = nameof(PuedeEjecutar))]
    private async Task Efectivo() => await ConfirmarAsync("Efectivo");
    [RelayCommand(CanExecute = nameof(PuedeEjecutar))]
    private async Task Tarjeta() => await ConfirmarAsync("Tarjeta");
    [RelayCommand(CanExecute = nameof(PuedeEjecutar))] private async Task TarjetaLey() => await ConfirmarAsync("TarjetaLey");

    /// <summary>
    /// FASE 1 (simulación): confirma, vacía el carrito y vuelve al inicio.
    /// Aquí, en producción, se enviaría el pedido al POS / impresora de cocina
    /// y/o se invocaría la terminal de pago.
    /// </summary>
    private async Task ConfirmarAsync(string metodo)
    {
        IsBusy = true;

        switch (metodo)
        {
            case "Efectivo":
                result = await _xmlService.PayCash(_carrito.Total);
                if (result.ResponseCode == 0)
                {
                    MostrarContenido = false;
                    BackgroundImage = _background.GetBackgroundBrush("PayResume");
                    await Task.Delay(2000);
                }
                else
                {
                    BackgroundImage = _background.GetBackgroundBrushWindows(nameof(PayView));
                    MostrarContenido = true;
                    MessageBox.Show($"Error al procesar el pago en efectivo. Intente nuevamente.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    IsBusy = false;
                    return;
                }
                break;
            case "Tarjeta":
                MostrarContenido = false;
                BackgroundImage = _background.GetBackgroundBrush("PayCard");
                result = await _xmlService.PayCard("CreditIdentifier", _carrito.Total, "CREDIT");
                if (result.ResponseCode == 0)
                {
                    BackgroundImage = _background.GetBackgroundBrush("PayResume");
                    await Task.Delay(1500);
                }
                else
                {
                    BackgroundImage = _background.GetBackgroundBrushWindows(nameof(PayView));
                    MostrarContenido = true;
                    MessageBox.Show($"Error al procesar el pago con tarjeta. Intente nuevamente.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    IsBusy = false;
                    return;
                }
                break;
            case "TarjetaLey":
                MostrarContenido = false;
                BackgroundImage = _background.GetBackgroundBrush("PayCard");
                result = await _xmlService.PayCard("TCLEYIdentifier", _carrito.Total, "\t\t");
                if (result.ResponseCode == 0)
                {
                    BackgroundImage = _background.GetBackgroundBrush("PayResume");
                    await Task.Delay(1500);
                }
                else
                {
                    BackgroundImage = _background.GetBackgroundBrushWindows(nameof(PayView));
                    MostrarContenido = true;
                    MessageBox.Show($"Error al procesar el pago con tarjeta Ley. Intente nuevamente.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    IsBusy = false;
                    return;
                }
                break;
        }
        _nav.NavegarNuevo<WelcomeViewModel>();
    }
    [RelayCommand] private void Regresar() { if (Origen is not null) _nav.Mostrar(Origen); }

}
