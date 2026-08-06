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
    private readonly IImageResolverService _imageResolver;

    public Product Producto { get; }

    [ObservableProperty] private int _cantidad = 1;
    [ObservableProperty] private ImageSource? _imagen;  // ← Observable para que la UI se actualice

    public string Nombre => Producto.Description;
    public string PrecioTexto => Producto.normal_price.ToString("C2");

    public ProductoItemViewModel(Product producto, IImageResolverService imageResolver)
    {
        Producto = producto;
        _imageResolver = imageResolver;

        _ = CargarImagenAsync();

    }
    public async Task CargarImagenAsync(CancellationToken token = default)
    {
        Imagen = await _imageResolver.ResolverAsync(Producto.upc, token: token);
    }
}
