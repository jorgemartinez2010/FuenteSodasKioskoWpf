using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Enums;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.Views;
using Microsoft.Extensions.Options;
using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Linq;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class WelcomeViewModel : BaseViewModel
{
    private readonly IMenuRepository _repo;
    private readonly CartService _carrito;
    private readonly NavigationService _nav;
    private readonly KioskService _kioskService;
    private readonly IXMLService _xmlService;
    private readonly IThemeProvider _marcaProvider;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LogoPath))]
    private Marca marca = new();
    private readonly PosSettings _posSettings;

    public string? LogoPath
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Marca?.Logo))
                return null;

            return Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Resources", "Images",
                    Marca.Logo);
        }
    }


    public WelcomeOrigen Origen { get; set; } = WelcomeOrigen.ReturnFromCompleteTransaction;

    //public ImageBrush? Background => _background.GetBackgroundBrushWindows(nameof(WelcomeView));

    public ObservableCollection<POSCodeMenuButton> Categorias { get; } = new();
    [ObservableProperty] private bool _isLoading = false;
    [ObservableProperty] private bool _availableCategory = false;
    [ObservableProperty] private string _btnStart = "INICIAR";
    [ObservableProperty] private bool _btnStartAppEnabled = true;
    public WelcomeViewModel(IOptions<PosSettings> options, IThemeProvider marcaProvider, IMenuRepository repo, CartService carrito, NavigationService nav, KioskService kioskService, IXMLService xmlService)
    {
        _posSettings = options.Value;
        _marcaProvider = marcaProvider;
        _repo = repo;
        _carrito = carrito;
        _nav = nav;
        _kioskService = kioskService;
        _xmlService = xmlService;
    }
    public override async Task LoadAsync()
    {
        // Nuevo cliente: limpiamos el carrito al volver a la bienvenida.
        _carrito.Vaciar();

        Marca = _marcaProvider.Theme;

        if (Origen != WelcomeOrigen.StartApp && Origen != WelcomeOrigen.SignOff)
        {
            BtnStartAppEnabled = false;
            await CargarCategorias();
        }
        IsLoading = false;

    }
    private async Task CargarCategorias()
    {
        IsLoading = true;
        AvailableCategory = true;

        Categorias.Clear();
        var result = await _repo.GetCategoriesAndSubCategories(2, "");
        var opciones = _posSettings.CategoriasParaMostrar.Split(',');
        if (result.IsSuccess)
        {
            Categorias.Clear();
            foreach (var CategoriasSeleccionadas in result.Data)
            {
                if (opciones.Contains(CategoriasSeleccionadas.BTransKey))
                    Categorias.Add(CategoriasSeleccionadas);
            }
        }
        IsLoading = false;

    }
    [RelayCommand]
    private async Task SeleccionarCategoriaAsync(POSCodeMenuButton categoria)
    {
        if (categoria is null) return;

        _nav.NavegarNuevo<MenuViewModel>(vm => vm.CategoriaTransKey = categoria.BTransKey);

    }
    [RelayCommand]
    private async Task SalirKiosko()
    {
        var result = await _kioskService.IntentarSalirAsync();

        if (result == SignOffResult.Exitosa)
            _nav.NavegarNuevo<WelcomeViewModel>(vm => vm.Origen = WelcomeOrigen.StartApp);
    }
    [RelayCommand]
    private async Task StartApp()
    {
        try
        {
            BtnStart = "INICIANDO...";
            IsLoading = true;

            var (requestId, responseCode) = await _xmlService.LoginPOS();
            if (responseCode == 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(_posSettings.TiempoEsperaInicioSesionSegundos));
                BtnStartAppEnabled = false;
                await CargarCategorias();
                return;
            }

            KioskMessageBox.Show(
                $"No fue posible iniciar sesión en el POS.\n\nResponseCode: {responseCode}\n\nInténtalo nuevamente.",
                "Inicio de sesión en POS",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            BtnStart = "INICIAR";
            IsLoading = false;
        }
        catch (Exception ex)
        {
            KioskMessageBox.Show(ex.Message, "Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Warning);
            BtnStart = "INICIAR";
            IsLoading = false;
        }
    }
}
