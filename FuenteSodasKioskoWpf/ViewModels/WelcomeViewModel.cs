using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.Views;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class WelcomeViewModel : BaseViewModel
{
    private readonly IMenuRepository _repo;
    private readonly CartService _carrito;
    private readonly NavigationService _nav;
    private readonly BackgroundService _background;
    private readonly KioskService _kioskService;
    public string LogoPath
    {
        get
        {
            if (string.IsNullOrEmpty(Marca?.Logo))
                return null;

            return Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "imagenes_productos",
                Marca.Logo);
        }
    }
    public ImageBrush? Background => _background.GetBackgroundBrushWindows(nameof(WelcomeView));

    [ObservableProperty] private Marca marca = new();

    public ObservableCollection<POSCodeMenuButton> Categorias { get; } = new();
    [ObservableProperty] private bool _isLoading = true;
    public WelcomeViewModel(IMenuRepository repo, CartService carrito, NavigationService nav, BackgroundService background, KioskService kioskService)
    {
        _repo = repo;
        _carrito = carrito;
        _nav = nav;
        _background = background;
        _kioskService = kioskService;
    }
    public override async Task LoadAsync()
    {
        // Nuevo cliente: limpiamos el carrito al volver a la bienvenida.
        _carrito.Vaciar();

        Marca = await _repo.ObtenerMarcaAsync();

        Categorias.Clear();
        var result = await _repo.GetCategoriesAndSubCategories(2, "");
        if (result.IsSuccess)
        {
            foreach (var c in result.Data)
                Categorias.Add(c);
        }
        IsLoading = false;

    }

    [RelayCommand]
    private void SeleccionarCategoria(POSCodeMenuButton categoria)
    {
        if (categoria is null) return;
        _nav.NavegarNuevo<MenuViewModel>(vm => vm.CategoriaTransKey = categoria.BTransKey);
    }
    [RelayCommand]
    private async Task SalirKiosko()
    {
        await _kioskService.IntentarSalirAsync();
    }
}
