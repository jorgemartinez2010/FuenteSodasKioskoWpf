using System;
using System.Collections.ObjectModel;
using System.Linq;
using FuenteSodasKioskoWpf.Models;

namespace FuenteSodasKioskoWpf.Services;

/// <summary>Carrito de la sesión actual (singleton compartido).</summary>
public class CartService
{
    public ObservableCollection<LineaPedido> Lineas { get; } = new();

    public event Action? CarritoCambiado;

    public int TotalPiezas => Lineas.Sum(l => l.Cantidad);
    public decimal Total; //=> Lineas.Sum(l => l.Importe);

    public void Agregar(LineaPedido linea) { Lineas.Add(linea); Notificar(); }
    public void Quitar(LineaPedido linea) { Lineas.Remove(linea); Notificar(); }

    public void CambiarCantidad(LineaPedido linea, int delta)
    {
        linea.Cantidad = Math.Max(0, linea.Cantidad + delta);
        Notificar();
    }

    public void Vaciar()
    {
        bool habiaItems = Lineas.Any();
        Lineas.Clear();
        if (habiaItems) Notificar(); // solo notifica si había algo que limpiar
    }

    public void Notificar() => CarritoCambiado?.Invoke();
}
