using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Interfaces.Images;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.Views;
using Microsoft.Extensions.Options;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class MenuViewModel : BaseViewModel
{
    private readonly IMenuRepository _repo;
    private readonly IImageResolverService _imageResolverService;
    private readonly CartService _carrito;
    private readonly NavigationService _nav;
    private readonly IXMLService _xmlService;
    private readonly CallbackViewModel _callbackViewModel;
    private readonly IThemeProvider _marcaProvider;
    private readonly IDialogService _dialogService;
    private readonly PosSettings _posSettings;
    private CancellationTokenSource? _ctsProductos;
    private CancellationTokenSource? _ctsImagenes;

    //public ImageBrush? Background => _background.GetBackgroundBrushWindows(nameof(MenuView));

    [ObservableProperty] private Marca _marca = new();
    [ObservableProperty] private string _categoriaTransKey = string.Empty;
    [ObservableProperty] private SubcategoriaItemViewModel? _subcategoriaSeleccionada;
    [ObservableProperty] private bool _isLoadingCategories = true;
    [ObservableProperty] private bool _isLoadingSubcategories = true;
    [ObservableProperty] private bool _isLoadingProducts = true;

    public ObservableCollection<POSCodeMenuButton> Categorias { get; } = new();
    public ObservableCollection<SubcategoriaItemViewModel> Subcategorias { get; } = new();
    public ObservableCollection<ProductoItemViewModel> Productos { get; } = new();
    public int TotalPiezas => _carrito.TotalPiezas;
    public string TotalCarritoTexto => _carrito.Total.ToString("C2");
    public bool HayItems => _carrito.TotalPiezas > 0;
    public string PagarTexto => HayItems ? $"{TotalCarritoTexto}" : "$0.00";
    public string? LogoPath
    {
        get
        {
            if (string.IsNullOrEmpty(Marca?.Logo))
                return null;

            return Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Resources", "Images",
            Marca.Logo);
        }
    } 
    private bool CanOpenCardBeneficios() => HayItems;

    public MenuViewModel(IMenuRepository repo, IThemeProvider marcaProvider, IImageResolverService imageResolverService, ImageService imageService, CartService carrito, NavigationService nav, BackgroundService background, IXMLService xmlService, CallbackViewModel callbackViewModel, IDialogService dialogService, IOptions<PosSettings> posSettings)
    {
        _marcaProvider = marcaProvider;
        _repo = repo;
        _imageResolverService = imageResolverService;
        _carrito = carrito;
        _posSettings = posSettings.Value;
        _dialogService = dialogService;
        _nav = nav;
        _carrito.CarritoCambiado += OnCarritoCambiado;
        _carrito.TotalPosActualizado += OnTotalActualizado;
        _xmlService = xmlService;
        _callbackViewModel = callbackViewModel;
    }
    private void OnTotalActualizado()
    {
        OnPropertyChanged(nameof(PagarTexto));
        OnPropertyChanged(nameof(TotalCarritoTexto));
    }
    public void OnCarritoCambiado()
    {
        OnPropertyChanged(nameof(TotalPiezas));
        OnPropertyChanged(nameof(TotalCarritoTexto));
        OnPropertyChanged(nameof(HayItems));
        OnPropertyChanged(nameof(PagarTexto));
    }

    public override async Task LoadAsync()
    {
        IsBusy = true;

        Marca = _marcaProvider.Theme;
        Categorias.Clear();
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var result = await _repo.GetCategoriesAndSubCategories(2, "");
        watch.Stop();
        var elapsedMs = watch.ElapsedMilliseconds;

        AppLog.Registrar("Tiempo de consulta de categorías en la base de datos", $"Tiempo de carga: {elapsedMs} ms");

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
        IsLoadingCategories = false;
        await CargarCategoriaAsync(CategoriaTransKey);

        IsBusy = false;
    }

    private async Task CargarCategoriaAsync(string categoriaTransKey)
    {
        CategoriaTransKey = categoriaTransKey;
        Subcategorias.Clear();

        var watch = System.Diagnostics.Stopwatch.StartNew();
        var result = await _repo.GetCategoriesAndSubCategories(5, categoriaTransKey);
        watch.Stop();
        var elapsedMs = watch.ElapsedMilliseconds;

        AppLog.Registrar("Tiempo de consulta de subcategorías en la base de datos", $"Tiempo de carga: {elapsedMs} ms");

        if (!result.IsSuccess) return;

        foreach (var s in result.Data)
            Subcategorias.Add(new SubcategoriaItemViewModel(s, _imageResolverService));
        IsLoadingSubcategories = false;
        Productos.Clear();
        if (Subcategorias.Count > 0)
            await SeleccionarSubcategoriaAsync(Subcategorias[0]);
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task SeleccionarSubcategoriaAsync(SubcategoriaItemViewModel sub)
    {
        if (sub is null) return;

        // Cancelar carga anterior de productos (BD)
        if (_ctsProductos != null)
        {
            await _ctsProductos.CancelAsync();
            _ctsProductos.Dispose();
        }
        _ctsProductos = new CancellationTokenSource();
        var tokenProductos = _ctsProductos.Token;

        // Cancelar descarga anterior de imágenes
        if (_ctsImagenes != null)
        {
            await _ctsImagenes.CancelAsync();
            _ctsImagenes.Dispose();
        }
        _ctsImagenes = new CancellationTokenSource();
        var tokenImagenes = _ctsImagenes.Token;

        foreach (var s in Subcategorias) s.Seleccionada = false;
        sub.Seleccionada = true;
        SubcategoriaSeleccionada = sub;
        Productos.Clear();
        CategoriaTransKey = sub.TransKey;
        IsLoadingProducts = true;

        try
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var result = await _repo.GetProducts(1, CategoriaTransKey, tokenProductos);
            watch.Stop();
            var elapsedMs = watch.ElapsedMilliseconds;

            AppLog.Registrar("Tiempo de consulta de productos en la base de datos", $"Tiempo de carga: {elapsedMs} ms");

            // Si ya cancelaron esta carga, no actualizar UI
            if (tokenProductos.IsCancellationRequested) 
                return;
            if (!result.IsSuccess) return;

            var items = result.Data
                .Select(p => new ProductoItemViewModel(p, _imageResolverService))
                .ToList();

            foreach (var item in items)
                Productos.Add(item);

            // Precarga en background con el token de cancelación
            _imageResolverService.PrecargarEnBackground(
                result.Data.Select(p => p.upc),
                tokenImagenes
            );


            // Guardar los UPCs de los productos en la subcategoría para que se puedan descargar las imágenes
            sub.UpcsProductos = result.Data.Select(p => p.upc);

            // Ambas en background, ninguna bloquea la UI
            _ = DescargarImagenesSubcategoriasAsync(Subcategorias.ToList(), tokenImagenes);
            //_ = DescargarImagenesProductosAsync(items, tokenImagenes);
        }
        catch (OperationCanceledException)
        {
            Debug.WriteLine($"[Menu] Carga cancelada → {sub.TransKey}");
        }
        catch (Exception ex)
        {
            AppLog.Registrar("MenuViewModel", ex);
        }
        finally
        {
            // Solo quitar el spinner si esta carga no fue cancelada
            if (!tokenProductos.IsCancellationRequested)
                IsLoadingProducts = false;
        }
    }

    private async Task DescargarImagenesSubcategoriasAsync(
        IList<SubcategoriaItemViewModel> subcategorias,
        CancellationToken token)
    {
        var semaforo = new SemaphoreSlim(3);
        //Verificar que imagen toma primero
        var tareas = subcategorias.Select(async sub =>
        {
            if (token.IsCancellationRequested) return;
            await semaforo.WaitAsync(token);
            try
            {
                // Si aún no tiene UPCs, obtenerlos
                if (!sub.UpcsProductos.Any())
                {
                    var result = await _repo.GetProducts(1, sub.TransKey);
                    if (result.IsSuccess)
                        sub.UpcsProductos = result.Data.Select(p => p.upc);
                }

                await sub.InicializarImagenAsync();
            } 
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                AppLog.Registrar("MenuViewModel", ex);
                System.Diagnostics.Debug.WriteLine(
                    $"[Subcategoria] Error {sub.TransKey}: {ex.Message}");
            }
            finally { semaforo.Release(); }
        });

        try { await Task.WhenAll(tareas); }
        catch (OperationCanceledException) { }catch (Exception ex)
        {
            AppLog.Registrar("MenuViewModel", ex);
        }

        System.Diagnostics.Debug.WriteLine("[ImageService] Subcategorías completadas.");
    }

    [RelayCommand]
    private async Task SeleccionarCategoriaAsync(POSCodeMenuButton categoria)
    {
        if (categoria is null || categoria.BTransKey == CategoriaTransKey) return;
        await CargarCategoriaAsync(categoria.BTransKey);
    }

    [RelayCommand]
    private async Task AgregarAsync(ProductoItemViewModel item)
    {
        if (item is null) return;

        var resultado = await _nav.MostrarDialogoAsync<CustomizeView, CustomizeViewModel>(vm =>
        {
            vm.Trigger = CategoriaTransKey;
            vm.Producto = item.Producto;
            vm.Cantidad = item.Cantidad;
            vm.Imagen = item.Imagen;
            vm.Origen = this;
        });

        if(resultado != true)
            return;

        item.Cantidad = 1;
    }
    [RelayCommand]
    private async Task AgregarUnoDirecto(ProductoItemViewModel item)
    {
        if (item is null) return;

        var resultado = await _nav.MostrarDialogoAsync<CustomizeView, CustomizeViewModel>(vm =>
        {
            vm.Trigger = CategoriaTransKey;
            vm.Producto = item.Producto;
            vm.Cantidad = item.Cantidad;
            vm.Imagen = item.Imagen;
            vm.Origen = this;
        });

        if (resultado != true)
            return;

        item.Cantidad = 1;
    }
    [RelayCommand] private void Mas(ProductoItemViewModel item) { if (item is not null) item.Cantidad++; }
    [RelayCommand] private void Menos(ProductoItemViewModel item) { if (item is not null && item.Cantidad > 1) item.Cantidad--; }

    [RelayCommand] private void AbrirCarrito() => _nav.NavegarNuevo<CartViewModel>(vm => vm.Origen = this);

    [RelayCommand]
    private void Pagar()
    {
        if (!HayItems) return;
        _nav.NavegarNuevo<PayViewModel>(vm => vm.Origen = this);
    }

    [RelayCommand] private void Regresar() => _nav.NavegarNuevo<WelcomeViewModel>();

    [RelayCommand(CanExecute = nameof(CanOpenCardBeneficios))]
    private async Task TarjBeneficiosAsync()
    {
        // 1. Capturar número de empleado
        var dlg = new CardBeneficiosDialog { Owner = Application.Current.MainWindow };
        if (dlg.ShowDialog() != true) return;

        try
        {
            // 2. Enviar AddCustomer — CallbackViewModel maneja las ventanas intermedias
            var result = await _xmlService.AddCustomer(dlg.Pin, _callbackViewModel);

            if(result.AddCustomerResult.ResponseCode == 0)
            {
                var resultTotal = await _xmlService.GetTotal();
                _carrito.Total = resultTotal.Total;
                _carrito.MarcarBeneficiosValidados(true);
            }
        }
        catch (OperationCanceledException)
        {
            // El usuario canceló el flujo de callback
            // No hacemos nada más — simplemente no se validan beneficios
        }
        catch (Exception ex)
        {
            // Errores de red/TCP/parseo — considera loggear y mostrar mensaje al usuario
            AppLog.Registrar("MenuViewModel", ex);
            AppLog.MostrarEnPantalla(ex);
        }
    }
    [RelayCommand]
    private async Task GrabAndGoAsync()
    {
        var producto = await _dialogService.MostrarEscaneoManualAsync();
        if (producto != null)
        {
            Debug.WriteLine(producto);
        }
    }
}
