using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Interfaces.Images;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using System.Windows.Input;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.ViewModels;

/// <summary>Envoltorio de un producto para la tarjeta del grid (imagen + cantidad editable).</summary>
public partial class ProductoItemViewModel : ObservableObject
{
    private readonly ImageService _imagenes;
    private readonly IImageResolverService _imageResolver;

    public Product Producto { get; }

    [ObservableProperty] private int _cantidad = 1;
    [ObservableProperty] private ImageSource? _imagen;  // ← Observable para que la UI se actualice

    public string Nombre => Producto.Description;
    public string PrecioTexto => Producto.normal_price.ToString("C2");

    public ProductoItemViewModel(Product producto, IImageResolverService imageResolver)
    {
        Producto = producto;
        //_imagenes = imagenes;
        _imageResolver = imageResolver;

        _ = CargarImagenAsync();

    }
    public async Task CargarImagenAsync(CancellationToken token = default)
    {
        Imagen = await _imageResolver.ResolverAsync(Producto.upc, token: token);
    }
    private async Task InicializarAsync(Product producto)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        Imagen = await _imagenes.ImagenProductoAsync(producto.upc);
        watch.Stop();
        var elapsedMs = watch.ElapsedMilliseconds;

        AppLog.Registrar($"Tiempo de carga de imagen del producto {producto.BDescripcion}", $"Tiempo de carga: {elapsedMs} ms");

    }
    /// <summary>
    /// Llamar este método desde el ViewModel padre después de crear la lista.
    /// Si la imagen ya estaba en disco, no hace nada extra.
    /// </summary>
    public async Task InicializarImagenAsync(bool esCaja = false)
    {
        if (Imagen != null)
        {
            System.Diagnostics.Debug.WriteLine($"[Producto] {Producto.upc} → ya tiene imagen, skip");
            return;
        }
        Imagen = await _imagenes.ImagenProductoAsync(Producto.upc, esCaja: false);
    }
}
