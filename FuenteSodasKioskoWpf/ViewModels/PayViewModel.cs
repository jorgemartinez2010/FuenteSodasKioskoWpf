using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net.Sockets;
using System.Windows;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class PayViewModel : BaseViewModel
{
    private readonly CartService _carrito;
    private readonly NavigationService _nav;
    private readonly ITicketPrinterService _ticketPrinter;
    private readonly IXMLService _xmlService;
    public ObservableCollection<LineaPedido> Lineas => _carrito.Lineas;
    public string TotalTexto => _carrito.Total.ToString("C2");

    public PayViewModel(CartService carrito, NavigationService nav, ITicketPrinterService ticketPrinter, IXMLService xmlService)
    {
        _carrito = carrito;
        _nav = nav;
        _ticketPrinter = ticketPrinter;
        _xmlService = xmlService;
    }

    [RelayCommand] private void Efectivo() => Confirmar("Efectivo");
    [RelayCommand] private void Tarjeta() => Confirmar("Tarjeta");

    /// <summary>
    /// FASE 1 (simulación): confirma, vacía el carrito y vuelve al inicio.
    /// Aquí, en producción, se enviaría el pedido al POS / impresora de cocina
    /// y/o se invocaría la terminal de pago.
    /// </summary>
    private void Confirmar(string metodo)
    {
        var result = _xmlService.EnviarPagoAsync();
        Debug.WriteLine(result);

        decimal total = _carrito.Total;
        MessageBox.Show(
            $"Pago simulado con {metodo}.\nTotal: {total:C2}\n\nTu pedido ha sido registrado.",
            "¡Gracias por tu compra!", MessageBoxButton.OK, MessageBoxImage.Information);
        var ticket = new TicketInfo
        {
            MetodoPago = metodo,
            Total = _carrito.Total,
            Fecha = DateTime.Now,
            Items = _carrito.Lineas.Select(i => new TicketItem
            {
                Nombre = i.Descripcion,
                Cantidad = i.Cantidad,
                Precio = i.PrecioBase
            }).ToList()
        };

        _ticketPrinter.ImprimirTicketUsuario(ticket);
        _ticketPrinter.ImprimirTicketCocina(ticket);

        _carrito.Vaciar();
        _nav.NavegarNuevo<WelcomeViewModel>();
    }
    [RelayCommand] private void Regresar() { if (Origen is not null) _nav.Mostrar(Origen); }
}
