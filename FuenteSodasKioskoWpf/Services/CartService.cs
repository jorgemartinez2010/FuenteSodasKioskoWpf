using FuenteSodasKioskoWpf.Models;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;

namespace FuenteSodasKioskoWpf.Services;

/// <summary>Carrito de la sesión actual (singleton compartido).</summary>
public class CartService
{
    public ObservableCollection<LineaPedido> Lineas { get; } = new();
    public bool BeneficiosValidados { get; private set; }

    public event Action? BeneficiosValidadosCambiado;
    public event Action? CarritoCambiado;
    public event Action? TotalPosActualizado;
    /// <summary>
    /// Total de piezas en el carrito, sumando la cantidad de cada línea. Se calcula dinámicamente a partir de las líneas actuales.
    /// </summary>
    public int TotalPiezas => Lineas.Sum(l => l.Cantidad);
    private decimal _total;
    public decimal Total
    {
        get => _total;
        set
        {
            if (_total == value) return;

            _total = value;
            TotalPosActualizado?.Invoke();
        }
    }
    public void MarcarBeneficiosValidados(bool exitoso)
    {
        BeneficiosValidados = exitoso;
        BeneficiosValidadosCambiado?.Invoke();
    }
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
        Total = 0m;
        if (habiaItems) Notificar(); // solo notifica si había algo que limpiar
        if (BeneficiosValidados)
            BeneficiosValidados = false;

    }

    public void Notificar() => CarritoCambiado?.Invoke();
}
