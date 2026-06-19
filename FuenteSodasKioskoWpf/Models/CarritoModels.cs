using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FuenteSodasKioskoWpf.Models;

/// <summary>Una opción de personalización elegida por el cliente, con su cantidad.</summary>
public class OpcionSeleccionada
{
    public string GrupoDescripcion { get; set; } = string.Empty;
    public string OpcionDescripcion { get; set; } = string.Empty;
    public int Cantidad { get; set; } = 1;
    public decimal PrecioExtraUnitario { get; set; }

    public decimal PrecioExtraTotal => PrecioExtraUnitario * Cantidad;

    public string Resumen => Cantidad > 1 ? $"{OpcionDescripcion} x{Cantidad}" : OpcionDescripcion;
}

/// <summary>Una línea del carrito: producto + personalización + cantidad.
/// Observable para que al cambiar la cantidad se actualicen importe y textos.</summary>
public partial class LineaPedido : ObservableObject
{
    public string Upc { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal PrecioBase { get; set; }
    public List<OpcionSeleccionada> Opciones { get; set; } = new();

    [ObservableProperty] private int _cantidad = 1;

    /// <summary>Miniatura del producto (resuelta por ImageService al agregar).</summary>
    public ImageSource? Imagen { get; set; }

    public decimal PrecioUnitario => PrecioBase + Opciones.Sum(o => o.PrecioExtraTotal);
    public decimal Importe => PrecioUnitario * Cantidad;

    public bool TieneOpciones => Opciones.Count > 0;
    public string ResumenOpciones => string.Join(". ", Opciones.Select(o => o.Resumen));

    // Versiones formateadas (pesos) para enlazar directo en XAML.
    public string PrecioUnitarioTexto => PrecioUnitario.ToString("C2");
    public string ImporteTexto => Importe.ToString("C2");
    public string CantidadTexto => $"x {Cantidad}";
    public string DetalleLinea => $"{PrecioUnitarioTexto} x {Cantidad}";

    partial void OnCantidadChanged(int value)
    {
        OnPropertyChanged(nameof(Importe));
        OnPropertyChanged(nameof(ImporteTexto));
        OnPropertyChanged(nameof(CantidadTexto));
        OnPropertyChanged(nameof(DetalleLinea));
        OnPropertyChanged(nameof(PrecioUnitario));
        OnPropertyChanged(nameof(PrecioUnitarioTexto));
    }
}
