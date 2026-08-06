using System.Diagnostics;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using FuenteSodasKioskoWpf.Interfaces.Images;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;

namespace FuenteSodasKioskoWpf.ViewModels;

/// <summary>Subcategoría para la barra vertical izquierda (imagen + estado seleccionado).</summary>
public partial class SubcategoriaItemViewModel : ObservableObject
{
    private readonly ImageService _imagenes;
    private readonly IImageResolverService _imagenesResolver;
    public POSCodeMenuButton Subcategoria { get; }

    [ObservableProperty] private ImageSource? _imagen;  // ← Observable para que UI se actualice
    [ObservableProperty] private bool _seleccionada;

    public string Nombre => Subcategoria.BDescripcion;
    public string TransKey => Subcategoria.BTransKey;

    // Se asignan desde el ViewModel padre después de cargar los productos
    public IEnumerable<string> UpcsProductos { get; set; } = Enumerable.Empty<string>();

    public SubcategoriaItemViewModel(POSCodeMenuButton subcategoria, ImageService imagenes, IImageResolverService imagenesResolver)
    {
        Subcategoria = subcategoria;
        _imagenes = imagenes;
        _imagenesResolver = imagenesResolver;

        _ = InicializarImagenAsync();
    }
    public async Task InicializarImagenAsync(CancellationToken token = default)
    {
        Imagen = await _imagenesResolver.ResolverSubcategoriaAsync(TransKey, UpcsProductos, token);
    }
}
