using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;

namespace FuenteSodasKioskoWpf.ViewModels;

/// <summary>Subcategoría para la barra vertical izquierda (imagen + estado seleccionado).</summary>
public partial class SubcategoriaItemViewModel : ObservableObject
{
    private readonly ImageService _imagenes;

    public POSCodeMenuButton Subcategoria { get; }

    [ObservableProperty] private ImageSource? _imagen;  // ← Observable para que UI se actualice
    [ObservableProperty] private bool _seleccionada;

    public string Nombre => Subcategoria.BDescripcion;
    public string TransKey => Subcategoria.BTransKey;

    // ✅ Se asignan desde el ViewModel padre después de cargar los productos
    public IEnumerable<string> UpcsProductos { get; set; } = Enumerable.Empty<string>();

    public SubcategoriaItemViewModel(POSCodeMenuButton subcategoria, ImageService imagenes)
    {
        Subcategoria = subcategoria;
        _imagenes = imagenes;

        // Intento síncrono primero (solo local, sin red)
        _ = InicializarAsync(Subcategoria);
    }
    private async Task InicializarAsync(POSCodeMenuButton subcategoria)
    {
        Imagen = await _imagenes.ImagenSubcategoriaAsync(subcategoria.BTransKey, UpcsProductos);
    }
    public async Task InicializarImagenAsync(bool esCaja = false)
    {
      //  System.Diagnostics.Debug.WriteLine(
      //$"[Sub] InicializarImagenAsync → TransKey: {TransKey} | ");
      //$"Imagen actual: {(_imagen == null ? "null" : "tiene imagen")} | " +

      //$"UPCs: {UpcsProductos.Count()}");
        // Si ya encontró imagen local en el constructor, no hacer nada
        if (_imagen != null) return;

        // Buscar/descargar usando los UPCs de sus productos
        Imagen = await _imagenes.ImagenSubcategoriaAsync(TransKey, UpcsProductos, esCaja);

        System.Diagnostics.Debug.WriteLine(
    $"[Sub] Resultado → TransKey: {TransKey} | " +
    $"Imagen: {(Imagen == null ? "null (no descargó)" : "OK ✓")}");
    }
}
