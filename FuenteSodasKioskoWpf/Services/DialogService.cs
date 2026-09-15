using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Models.Response;
using FuenteSodasKioskoWpf.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FuenteSodasKioskoWpf.Services
{

    public class DialogService : IDialogService
    {
        private readonly IBuscadorProductoPorCodigo _buscar;
        private readonly CartService _cartService; // o ICartService si tienes la interfaz

        public DialogService(IBuscadorProductoPorCodigo buscar, CartService cartService)
        {
            _buscar = buscar;
            _cartService = cartService;
        }

        public Task<AddItemGrabGoResponse?> MostrarEscaneoManualAsync()
        {
            var window = new Grab_GoModal(codigo => _buscar.BuscarAsync(codigo), _cartService)
            {
                Owner = Application.Current.MainWindow
            };

            window.ShowDialog();
            return Task.FromResult(window.ProductoEncontrado);
        }
    }
}
