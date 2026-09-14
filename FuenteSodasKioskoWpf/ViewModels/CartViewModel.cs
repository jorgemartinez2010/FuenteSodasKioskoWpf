using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class CartViewModel : BaseViewModel
{
    private readonly CartService _carrito;
    private readonly NavigationService _nav;
    private readonly IXMLService _xml;

    public ObservableCollection<LineaPedido> Lineas => _carrito.Lineas;

    public string TotalTexto => _carrito.Total.ToString("C2");
    public bool HayItems => _carrito.TotalPiezas > 0;

    public int TotalArticulos => _carrito.TotalPiezas;

    public CartViewModel(CartService carrito, NavigationService nav, IXMLService xmlService)
    {
        _carrito = carrito;
        _nav = nav;
        _xml = xmlService;

        _carrito.CarritoCambiado += RefrescarOptimista;
        _carrito.TotalPosActualizado += RefrescarTotalConfirmado;
    }

    private void RefrescarOptimista()
    {
        OnPropertyChanged(nameof(TotalTexto));
        OnPropertyChanged(nameof(HayItems));
        OnPropertyChanged(nameof(TotalArticulos));
    }

    private void RefrescarTotalConfirmado()
    {
        OnPropertyChanged(nameof(TotalTexto));
    }

    [RelayCommand] private void Mas(LineaPedido l) => _carrito.CambiarCantidad(l, +1);
    [RelayCommand]
    private void Menos(LineaPedido l)
    {
        if (l.Cantidad > 1)
            _carrito.CambiarCantidad(l, -1);

    }
    [RelayCommand]
    private void Quitar(LineaPedido l)
    {
        _carrito.Quitar(l);
        if (!HayItems)
            Cerrar();
    }
    [RelayCommand] private void Cerrar() { if (Origen is not null) _nav.Mostrar(Origen); }

    [RelayCommand]
    private void HacerPedido()
    {
        if (!HayItems) return;
        _nav.NavegarNuevo<PayViewModel>(vm => vm.Origen = Origen);
    }
}
