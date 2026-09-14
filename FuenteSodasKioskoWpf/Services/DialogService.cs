using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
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
        public DialogService(IBuscadorProductoPorCodigo buscar)
        {
            _buscar = buscar;
        }
        public Task<Producto?> MostrarEscaneoManualAsync()
        {
            var window = new Grab_GoModal(codigo => _buscar.BuscarAsync(codigo))
            {
                Owner = Application.Current.MainWindow
            };

            window.ShowDialog();
            return Task.FromResult(window.ProductoEncontrado);
        }
    }
}
