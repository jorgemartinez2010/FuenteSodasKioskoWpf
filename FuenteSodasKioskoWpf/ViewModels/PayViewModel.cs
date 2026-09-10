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
using System.Media;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class PayViewModel : BaseViewModel
{
    private readonly CartService _carrito;
    private readonly NavigationService _nav;
    private readonly IXMLService _xmlService;
    private readonly BackgroundService _background;
    private readonly IThemeProvider _marcaProvider;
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
    private readonly SoundPlayer _sonidoConfirmacion;

    public string? LogoPath
    {
        get
        {
            Debug.WriteLine("[Imagen de logo:] " + Marca.Logo);

            if (string.IsNullOrWhiteSpace(Marca?.Logo))
                return null;
            return Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Resources", "Images",
                    Marca.Logo);
        }
    }

    public string? TerminalPagoPath
    {
        get
        {
            Debug.WriteLine("[Imagen de terminal de pago:] " + Marca.TerminalPago);
            if (string.IsNullOrWhiteSpace(Marca?.TerminalPago))
                return null;
            return Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Resources", "Images",
                    Marca.TerminalPago);
        }
    }

    [NotifyPropertyChangedFor(nameof(LogoPath))]
    [NotifyPropertyChangedFor(nameof(TerminalPagoPath))]
    [ObservableProperty]
    private Marca marca = new();

    public ObservableCollection<LineaPedido> Lineas => _carrito.Lineas;
    public string TotalTexto => _carrito.Total.ToString("C2");
    public int TotalArticulos => _carrito.TotalPiezas;
    [ObservableProperty]
    private PayStatus payStatus;

    [ObservableProperty]
    private string numeroPedido;

    [ObservableProperty]
    private int segundosRestantes = 5; // ajusta el tiempo que necesites

    private DispatcherTimer _countdownTimer;
    public PayViewModel(CartService carrito, NavigationService nav, BackgroundService background, IXMLService xmlService, IThemeProvider marcaprovider)
    {
        _carrito = carrito;
        _nav = nav;
        _background = background;
        _xmlService = xmlService;
        _marcaProvider = marcaprovider;
        //BackgroundImage = _background.GetBackgroundBrushWindows(nameof(PayView));

        var uri = new Uri(
            "pack://application:,,,/Resources/Fresh%20Market%20-%20Sonic%20Logo.wav",
            UriKind.Absolute);

        var streamInfo = Application.GetResourceStream(uri);
        _sonidoConfirmacion = new SoundPlayer(streamInfo.Stream);
        _sonidoConfirmacion.LoadAsync();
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
        Marca = _marcaProvider.Theme;

        var uri = new Uri(
            "pack://application:,,,/Resources/Fresh%20Market%20-%20Sonic%20Logo.wav",
            UriKind.Absolute);

        var streamInfo = Application.GetResourceStream(uri);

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
    }
    private async Task AplicarEstadoVisual(PayStatus estado)
    {
        PayStatus = estado;

        switch (estado)
        {
            case PayStatus.ProcesandoTarjeta:
                MostrarContenido = false;
                break;
            case PayStatus.ProcesandoEfectivo:
                MostrarContenido = true;
                break;
            case PayStatus.Exitoso:
                MostrarContenido = false;
                //BackgroundImage = _background.GetBackgroundBrushWindows(nameof(PayView));
                ReproducirSonidoConfirmacion();
                IniciarCountdown();
                break;
            case PayStatus.Error:
                MostrarContenido = true;
                //BackgroundImage = _background.GetBackgroundBrushWindows(nameof(PayView));
                IsBusy = false;
                break;
        }
    }
    private void ReproducirSonidoConfirmacion()
    {
        try
        {
            _sonidoConfirmacion.Play();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error reproduciendo sonido: {ex.Message}");
        }
    }
    [ObservableProperty]
    private double progresoBarra;

    //private DispatcherTimer _barraTimer;

    private void IniciarCountdown()
    {
        SegundosRestantes = 5;
        ProgresoBarra = 0;

        var inicio = System.Diagnostics.Stopwatch.StartNew();
        var duracionTotal = TimeSpan.FromSeconds(5);

        _countdownTimer?.Stop();
        _countdownTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(25) };
        _countdownTimer.Tick += (s, e) =>
        {
            var transcurrido = inicio.Elapsed;
            ProgresoBarra = Math.Min(transcurrido.TotalSeconds, 5);
            SegundosRestantes = 5 - (int)Math.Ceiling(transcurrido.TotalSeconds);

            if (transcurrido >= duracionTotal)
            {
                _countdownTimer.Stop();
                _nav.NavegarNuevo<WelcomeViewModel>();
            }
        };
        _countdownTimer.Start();
    }


    [RelayCommand(CanExecute = nameof(PuedeEjecutar))]
    private void Regresar() { if (Origen is not null) _nav.Mostrar(Origen); }
    public void Dispose()
    {
        _sonidoConfirmacion?.Dispose();
        _countdownTimer?.Stop();
        _countdownTimer = null;
    }
}
