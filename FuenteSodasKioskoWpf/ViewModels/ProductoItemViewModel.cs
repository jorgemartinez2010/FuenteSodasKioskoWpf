using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using System.Windows.Input;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.ViewModels;

/// <summary>Envoltorio de un producto para la tarjeta del grid (imagen + cantidad editable).</summary>
public partial class ProductoItemViewModel : ObservableObject
{
    private readonly ImageService _imagenes;

    public Product Producto { get; }

    [ObservableProperty] private int _cantidad = 1;
    [ObservableProperty] private ImageSource? _imagen;  // ← Observable para que la UI se actualice

    public string Nombre => Producto.Description;
    public string PrecioTexto => Producto.normal_price.ToString("C2");

    public ProductoItemViewModel(Product producto, ImageService imagenes)
    {
        Producto = producto;
        _imagenes = imagenes;

        _ = InicializarAsync(producto);

    }
    private async Task InicializarAsync(Product producto)
    {
        Imagen = await _imagenes.ImagenProductoAsync(producto.upc);
    }
    /// <summary>
    /// Llamar este método desde el ViewModel padre después de crear la lista.
    /// Si la imagen ya estaba en disco, no hace nada extra.
    /// </summary>
    public async Task InicializarImagenAsync(bool esCaja = false)
    {
        if (_imagen != null)
        {
            System.Diagnostics.Debug.WriteLine($"[Producto] {Producto.upc} → ya tiene imagen, skip");
            return;
        }

        var sw = System.Diagnostics.Stopwatch.StartNew();
        System.Diagnostics.Debug.WriteLine($"[Producto] {Producto.upc} → buscando...");

        Imagen = await _imagenes.ImagenProductoAsync(Producto.upc, esCaja: false);

        sw.Stop();
        System.Diagnostics.Debug.WriteLine(
            $"[Producto] {Producto.upc} → {(Imagen == null ? "sin imagen" : "OK")} " +
            $"en {sw.ElapsedMilliseconds}ms");
    }
}
