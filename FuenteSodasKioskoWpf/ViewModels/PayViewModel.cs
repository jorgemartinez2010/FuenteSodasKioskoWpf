using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Enums;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.Views;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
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
    private bool PuedePagarConTarjetaLey() => _carrito.BeneficiosValidados && !IsBusy;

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
    private Task Efectivo() => ConfirmarAsync(new PaymentMethod(
        EstadoProcesando: PayStatus.ProcesandoEfectivo,
        Ejecutar: () => _xmlService.PayCash(_carrito.Total),
        MensajeError: "No se pudo procesar el pago en efectivo. Intente nuevamente."
    ));

    [RelayCommand(CanExecute = nameof(PuedeEjecutar))]
    private Task Tarjeta() => ConfirmarAsync(new PaymentMethod(
        EstadoProcesando: PayStatus.ProcesandoTarjeta,
        Ejecutar: () => _xmlService.PayCard("CreditIdentifier", _carrito.Total, "CREDIT"),
        MensajeError: "No se pudo procesar el pago con tarjeta. Intente nuevamente."
    ));
    [RelayCommand(CanExecute = nameof(PuedePagarConTarjetaLey))]
    private Task TarjetaLey() => ConfirmarAsync(new PaymentMethod(
        EstadoProcesando: PayStatus.ProcesandoTarjeta,
        Ejecutar: () => _xmlService.PayCard("TCLEYIdentifier", _carrito.Total, "\t\t"),
        MensajeError: "No se pudo procesar el pago con tarjeta Ley. Intente nuevamente."
    ));
    /// <summary>
    /// Confirma, vacía el carrito y vuelve al inicio.
    /// </summary>
    private async Task ConfirmarAsync(PaymentMethod metodo)
    {
        IsBusy = true;
        if (metodo.EstadoProcesando.HasValue)
            await AplicarEstadoVisual(metodo.EstadoProcesando.Value);

        try
        {
            result = await metodo.Ejecutar();
        }
        catch (Exception ex) when (ex is SocketException or IOException or TimeoutException or OperationCanceledException)
        {
            await AplicarEstadoVisual(PayStatus.Error);
            KioskMessageBox.Show(metodo.MensajeError, "No se proceso el pago", MessageBoxButton.OK, MessageBoxImage.Warning);
            IsBusy = false;
            return;
        }

        if (result.ResponseCode == 0)
        {
            await AplicarEstadoVisual(PayStatus.Exitoso);
        }
        else
        {
            await AplicarEstadoVisual(PayStatus.Error);
            KioskMessageBox.Show(metodo.MensajeError, "No se proceso el pago", MessageBoxButton.OK, MessageBoxImage.Warning);
            IsBusy = false;
            return;
        }
        _nav.NavegarNuevo<WelcomeViewModel>();
    }
    private async Task AplicarEstadoVisual(PayStatus estado)
    {
        switch (estado)
        {
            case PayStatus.ProcesandoTarjeta:
                MostrarContenido = false;
                BackgroundImage = _background.GetBackgroundBrush("PayCard");
                break;
            case PayStatus.ProcesandoEfectivo:
                MostrarContenido = true;
                break;
            case PayStatus.Exitoso:
                MostrarContenido = false;
                BackgroundImage = _background.GetBackgroundBrush("PayResume");
                await Task.Delay(1500);
                break;
            case PayStatus.Error:
                MostrarContenido = true;
                BackgroundImage = _background.GetBackgroundBrushWindows(nameof(PayView));
                IsBusy = false;
                break;
        }
    }
    [RelayCommand] private void Regresar() { if (Origen is not null) _nav.Mostrar(Origen); }

}
