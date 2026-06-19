using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.Views;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class MenuViewModel : BaseViewModel
{
    private readonly IMenuRepository _repo;
    private readonly ImageService _imageService;
    private readonly CartService _carrito;
    private readonly NavigationService _nav;
    private readonly BackgroundService _background;
    private CancellationTokenSource? _ctsImagenes;

    public ImageBrush? Background => _background.GetBackgroundBrush(nameof(MenuView));

    [ObservableProperty] private Marca _marca = new();
    [ObservableProperty] private string _categoriaTransKey = string.Empty;
    [ObservableProperty] private SubcategoriaItemViewModel? _subcategoriaSeleccionada;

    public ObservableCollection<POSCodeMenuButton> Categorias { get; } = new();
    public ObservableCollection<SubcategoriaItemViewModel> Subcategorias { get; } = new();
    public ObservableCollection<ProductoItemViewModel> Productos { get; } = new();

    public int TotalPiezas => _carrito.TotalPiezas;
    public string TotalCarritoTexto => _carrito.Total.ToString("C2");
    public bool HayItems => _carrito.TotalPiezas > 0;
    public string PagarTexto => HayItems ? $"Pagar  •  {TotalCarritoTexto}" : "Pagar";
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
    public MenuViewModel(IMenuRepository repo, ImageService imageService, CartService carrito, NavigationService nav, BackgroundService background)
    {
        _repo = repo;
        _imageService = imageService;
        _carrito = carrito;
        _nav = nav;
        _background = background;
        _carrito.CarritoCambiado += OnCarritoCambiado;
    }

    private void OnCarritoCambiado()
    {
        OnPropertyChanged(nameof(TotalPiezas));
        OnPropertyChanged(nameof(TotalCarritoTexto));
        OnPropertyChanged(nameof(HayItems));
        OnPropertyChanged(nameof(PagarTexto));
    }

    public override async Task LoadAsync()
    {
        Marca = await _repo.ObtenerMarcaAsync();

        Categorias.Clear();
        var result = await _repo.GetCategoriesAndSubCategories(2, "");
        if (result.IsSuccess)
        {
            foreach (var c in result.Data)
                Categorias.Add(c);
        }

        await CargarCategoriaAsync(CategoriaTransKey);
        OnCarritoCambiado();
    }

    private async Task CargarCategoriaAsync(string categoriaTransKey)
    {
        CategoriaTransKey = categoriaTransKey;
        Subcategorias.Clear();

        var result = await _repo.GetCategoriesAndSubCategories(5, categoriaTransKey);
        if (!result.IsSuccess) return;

        foreach (var s in result.Data)
            Subcategorias.Add(new SubcategoriaItemViewModel(s, _imageService));

        Productos.Clear();
        if (Subcategorias.Count > 0)
            await SeleccionarSubcategoriaAsync(Subcategorias[0]);
    }

    [RelayCommand]
    private async Task SeleccionarSubcategoriaAsync(SubcategoriaItemViewModel sub)
    {
        if (sub is null) return;

        _ctsImagenes?.CancelAsync();
        _ctsImagenes = new CancellationTokenSource();
        var token = _ctsImagenes.Token;

        foreach (var s in Subcategorias) s.Seleccionada = false;
        sub.Seleccionada = true;
        SubcategoriaSeleccionada = sub;
        Productos.Clear();
        CategoriaTransKey = sub.TransKey;

        var result = await _repo.GetProducts(1, CategoriaTransKey);
        if (!result.IsSuccess) return;

        var items = result.Data
            .Select(p => new ProductoItemViewModel(p, _imageService))
            .ToList();

        foreach (var item in items)
            Productos.Add(item);

        sub.UpcsProductos = result.Data.Select(p => p.upc);

        // PRIMERO: descargar todas las subcategorías (son pocas y son lo más visible)
        await DescargarImagenesSubcategoriasAsync(Subcategorias.ToList(), token);

        // DESPUÉS: descargar productos en segundo plano
        _ = DescargarImagenesProductosAsync(items, token);
    }

    private async Task DescargarImagenesSubcategoriasAsync(
        IList<SubcategoriaItemViewModel> subcategorias,
        CancellationToken token)
    {
        var semaforo = new SemaphoreSlim(3);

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
                System.Diagnostics.Debug.WriteLine(
                    $"[Subcategoria] Error {sub.TransKey}: {ex.Message}");
            }
            finally { semaforo.Release(); }
        });

        try { await Task.WhenAll(tareas); }
        catch (OperationCanceledException) { }

        System.Diagnostics.Debug.WriteLine("[ImageService] Subcategorías completadas.");
    }

    private async Task DescargarImagenesProductosAsync(
        IList<ProductoItemViewModel> items,
        CancellationToken token)
    {
        var semaforo = new SemaphoreSlim(3);

        var tareas = items.Select(async item =>
        {
            if (token.IsCancellationRequested) return;
            await semaforo.WaitAsync(token);
            try { await item.InicializarImagenAsync(); }
            catch (OperationCanceledException) { }
            finally { semaforo.Release(); }
        });

        try { await Task.WhenAll(tareas); }
        catch (OperationCanceledException)
        {
            System.Diagnostics.Debug.WriteLine("[ImageService] Descarga productos cancelada.");
        }
    }
    [RelayCommand]
    private async Task SeleccionarCategoriaAsync(POSCodeMenuButton categoria)
    {
        if (categoria is null || categoria.BTransKey == CategoriaTransKey) return;
        await CargarCategoriaAsync(categoria.BTransKey);
    }
    //private bool PuedeAgregar(ProductoItemViewModel item) => item?.Cantidad >= 1;

    [RelayCommand]
    //[RelayCommand(CanExecute = nameof(PuedeAgregar))]
    private async Task AgregarAsync(ProductoItemViewModel item)
    {
        if (item is null) return;
        //if (item.Cantidad < 1)
        //{
        //    MessageBox.Show(
        //        "Selecciona al menos 1 unidad antes de agregar.",
        //        "Cantidad requerida",
        //        MessageBoxButton.OK,
        //        MessageBoxImage.Warning);
        //    return;
        //}

        var grupos = await _repo.GetMenuModifiers(CategoriaTransKey);

        //if (grupos.Data.Headers.Count > 0)
        //{
        //    _nav.NavegarNuevo<CustomizeViewModel>(vm =>
        //    {
        //        vm.Trigger = CategoriaTransKey;
        //        vm.Upc = item.Producto.upc;
        //        vm.Cantidad = item.Cantidad;
        //        vm.Origen = this;
        //    });
        //    item.Cantidad = 0;
        //    return;
        //}
        _nav.NavegarNuevo<CustomizeViewModel>(vm =>
        {
            vm.Trigger = CategoriaTransKey;
            vm.Upc = item.Producto.upc;
            vm.Cantidad = item.Cantidad;
            vm.Origen = this;
        });
        item.Cantidad = 0;
        //return;
        //int cantidad = item.Cantidad > 0 ? item.Cantidad : 1;
        //_carrito.Agregar(new LineaPedido
        //{
        //    Upc = item.Producto.upc,
        //    Descripcion = item.Producto.BDescripcion,
        //    PrecioBase = item.Producto.normal_price,
        //    Cantidad = cantidad,
        //    Imagen = item.Imagen
        //});
        //item.Cantidad = 0;
    }
    [RelayCommand]
    private async Task AgregarUnoDirecto(ProductoItemViewModel item)
    {
        if (item is null) return;

        item.Cantidad = 1;

        var grupos = await _repo.GetMenuModifiers(CategoriaTransKey);

        if (grupos.Data.Headers.Count > 0)
        {
            //Verificar si se puede agregar en uno y uno dependiendo la cantidad
            _nav.NavegarNuevo<CustomizeViewModel>(vm =>
            {
                vm.Trigger = CategoriaTransKey;
                vm.Upc = item.Producto.upc;
                vm.Cantidad = item.Cantidad;
                vm.Origen = this;
            });
            item.Cantidad = 0;
            return;
        }

        int cantidad = item.Cantidad > 0 ? item.Cantidad : 1;
        _carrito.Agregar(new LineaPedido
        {
            Upc = item.Producto.upc,
            Descripcion = item.Producto.BDescripcion,
            PrecioBase = item.Producto.normal_price,
            Cantidad = cantidad,
            Imagen = item.Imagen
        });
        item.Cantidad = 0;
    }
    [RelayCommand] private void Mas(ProductoItemViewModel item) { if (item is not null) item.Cantidad++; }
    [RelayCommand] private void Menos(ProductoItemViewModel item) { if (item is not null && item.Cantidad > 0) item.Cantidad--; }

    [RelayCommand] private void AbrirCarrito() => _nav.NavegarNuevo<CartViewModel>(vm => vm.Origen = this);

    [RelayCommand]
    private void Pagar()
    {
        if (!HayItems) return;
        _nav.NavegarNuevo<PayViewModel>(vm => vm.Origen = this);
    }

    [RelayCommand] private void Regresar() => _nav.NavegarNuevo<WelcomeViewModel>();
}
