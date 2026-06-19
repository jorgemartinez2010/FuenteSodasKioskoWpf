using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class CustomizeViewModel : BaseViewModel
{
    private readonly IMenuRepository _repo;
    private readonly ImageService _imageService;
    private readonly CartService _carrito;
    private readonly NavigationService _nav;

    public string Trigger { get; set; } = string.Empty;
    public string Upc { get; set; } = string.Empty;

    [ObservableProperty] private string _nombreProducto = string.Empty;
    [ObservableProperty] private string _precioTexto = string.Empty;
    [ObservableProperty] private ImageSource? _imagen;
    [ObservableProperty] private int _cantidad = 1;

    private decimal _precioBase;

    public ObservableCollection<GrupoVM> Grupos { get; } = new();

    public CustomizeViewModel(IMenuRepository repo, ImageService imageService, CartService carrito, NavigationService nav)
    {
        _repo = repo;
        _imageService = imageService;
        _carrito = carrito;
        _nav = nav;
    }

    public override async Task LoadAsync()
    {
        var productos = await _repo.GetProducts(1, Trigger);
        var producto = productos.Data.FirstOrDefault(p => p.upc == Upc);
        if (producto is null) return;

        _precioBase = producto.normal_price;
        NombreProducto = producto.Description;
        PrecioTexto = producto.normal_price.ToString("C2");
        Imagen = await _imageService.ImagenProductoAsync(producto.upc, esCaja: false);
        //Imagen = _imagenes.ImagenProducto(producto.upc);

        var result = await _repo.GetMenuModifiers(Trigger);

        var grupos = result.Data.Headers;
        var opciones = result.Data.Options;

        Grupos.Clear();
        foreach (var g in grupos)
        {
            var gvm = new GrupoVM(g);
            foreach (var o in opciones.Where(o => o.MenuCab == Convert.ToString(g.Index)).OrderBy(o => o.BIndex))
                gvm.Opciones.Add(new OpcionVM(o, gvm));
            Grupos.Add(gvm);
        }
    }

    [RelayCommand] private void Mas() => Cantidad++;
    [RelayCommand] private void Menos() { if (Cantidad > 1) Cantidad--; }

    [RelayCommand]
    private void Continuar()
    {
        var seleccionadas = Grupos
            .SelectMany(g => g.Opciones)
            .Where(o => o.Seleccionada)
            .Select(o => new OpcionSeleccionada
            {
                GrupoDescripcion = o.Grupo.Encabezado.DescripcionMenu,
                OpcionDescripcion = o.Opcion.BDescripcion,
                Cantidad = o.Grupo.CapturaCantidad ? o.Cantidad : 1,
                PrecioExtraUnitario = o.Opcion.UPCCosto.Length > 0 ? 11.11m : 0m
            })
            .ToList();

        // Siempre agregar 1 unidad con esta configuración
        _carrito.Agregar(new LineaPedido
        {
            Upc = Upc,
            Descripcion = NombreProducto,
            PrecioBase = _precioBase,
            Cantidad = Cantidad, // <- siempre 1, cada vuelta es un producto
            Opciones = seleccionadas,
            Imagen = Imagen
        });

        if (Origen is not null) 
            _nav.Mostrar(Origen);
    }
    [RelayCommand]
    private void Regresar()
    {
        if (Origen is not null) _nav.Mostrar(Origen);
    }
}

/// <summary>Grupo de personalización con sus opciones.</summary>
public partial class GrupoVM : ObservableObject
{
    public POSMenuFuenteSodasCab Encabezado { get; }
    public ObservableCollection<OpcionVM> Opciones { get; } = new();

    public string Titulo => Encabezado.DescripcionMenu;
    public bool SeleccionObligatoria => Encabezado.SeleccionItem == 1;
    public bool EsMultiple => Encabezado.SeleccionMultiple == 1;
    public bool CapturaCantidad => Encabezado.CapturaCantidad == 1;
    public string Ayuda => Encabezado.SeleccionMultiple == 1
        ? $"Puedes elegir varias opciones"
        : "Elige una opción";

    public GrupoVM(POSMenuFuenteSodasCab encabezado) => Encabezado = encabezado;

    public void AsegurarSeleccionUnica(OpcionVM elegida)
    {
        if (EsMultiple) return;
        foreach (var o in Opciones)
            if (!ReferenceEquals(o, elegida)) o.Seleccionada = false;
    }
}

/// <summary>Una opción seleccionable.</summary>
public partial class OpcionVM : ObservableObject
{
    public POSMenuFuenteSodasDet Opcion { get; }
    public GrupoVM Grupo { get; }

    [ObservableProperty] private bool _seleccionada;
    [ObservableProperty] private int _cantidad = 1;

    public string Texto => Opcion.BDescripcion;
    public bool TienePrecioExtra => Opcion.UPCCosto.Length > 0;
    public static string PrecioExtraTexto => 11.11.ToString("C2"); //Opcion.PrecioExtra > 0 ? "+ " + Opcion.PrecioExtra.ToString("C2") : string.Empty;
    public bool MostrarCantidad => Grupo.CapturaCantidad && Seleccionada;

    public OpcionVM(POSMenuFuenteSodasDet opcion, GrupoVM grupo)
    {
        Opcion = opcion;
        Grupo = grupo;
    }

    partial void OnSeleccionadaChanged(bool value)
    {
        if (value) Grupo.AsegurarSeleccionUnica(this);
        OnPropertyChanged(nameof(MostrarCantidad));
    }

    [RelayCommand] private void Mas() => Cantidad++;
    [RelayCommand] private void Menos() { if (Cantidad > 1) Cantidad--; }
}
