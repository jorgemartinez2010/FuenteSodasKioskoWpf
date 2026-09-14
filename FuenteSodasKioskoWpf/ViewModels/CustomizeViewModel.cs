using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using MahApps.Metro.Actions;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class CustomizeViewModel : BaseViewModel
{
    private readonly IMenuRepository _repo;
    private readonly CartService _carrito;
    private readonly NavigationService _nav;
    public Product Producto { get; set; }

    public string Trigger { get; set; } = string.Empty;

    [ObservableProperty] private string _nombreProducto = string.Empty;
    [ObservableProperty] private string _precioTexto = string.Empty;
    [ObservableProperty] private ImageSource? _imagen;
    [ObservableProperty] private int _cantidad = 1;
    [ObservableProperty] private bool _containsIngredients = false;

    private decimal _precioBase;

    public ObservableCollection<GrupoVM> Grupos { get; } = new();

    public CustomizeViewModel(IMenuRepository repo, CartService carrito, NavigationService nav)
    {
        _repo = repo;
        _carrito = carrito;
        _nav = nav;
    }

    public override async Task LoadAsync()
    {
        if (Producto is null) return;

        _precioBase = Producto.normal_price;
        NombreProducto = Producto.Description;
        PrecioTexto = Producto.normal_price.ToString("C2");

        var result = await _repo.GetMenuModifiers(Trigger);

        var grupos = result.Data.Headers;
        var opciones = result.Data.Options;

        if(grupos.Count == 0 || opciones.Count == 0)
        {
            ContainsIngredients = false;
            return;
        }
        ContainsIngredients = true;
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
                PrecioExtraUnitario = 0m//o.Opcion.UPCCosto.Length > 0 ? 0m : 0m
            })
            .ToList();

        _carrito.Agregar(new LineaPedido
        {
            Upc = Producto.upc,
            Descripcion = NombreProducto,
            PrecioBase = _precioBase,
            Cantidad = Cantidad,
            Opciones = seleccionadas,
            Imagen = Imagen
        });

        SolicitarCierre?.Invoke(true);

        //if (Origen is MenuViewModel origenVm)
        //{
        //    origenVm.OnCarritoCambiado();
        //    _nav.Mostrar(Origen);
        //}
        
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

        foreach (var o in Opciones.Where(o => !ReferenceEquals(o, elegida)))
            o.Seleccionada = false;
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
    public static string PrecioExtraTexto => 0.00.ToString("C2");
    public bool MostrarCantidad => Grupo.CapturaCantidad && Seleccionada;

    public OpcionVM(POSMenuFuenteSodasDet opcion, GrupoVM grupo)
    {
        Opcion = opcion;
        Grupo = grupo;
    }

    partial void OnSeleccionadaChanged(bool value)
    {
        //if (value) Grupo.AsegurarSeleccionUnica(this);
        //OnPropertyChanged(nameof(MostrarCantidad));
    }

    [RelayCommand] private void Mas() => Cantidad++;
    [RelayCommand] private void Menos() { if (Cantidad > 1) Cantidad--; }

}

