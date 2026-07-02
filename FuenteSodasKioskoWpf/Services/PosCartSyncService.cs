using FuenteSodasKioskoWpf.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services
{
    public partial class PosCartSyncService : IDisposable
    {
        private readonly CartService _cart;
        private readonly IXMLService _xml;
        private bool _disposed;

        public event Action<bool, int>? SincronizacionCompletada; // bool=éxito, int=responseCode

        public PosCartSyncService(CartService cart, IXMLService xml)
        {
            _cart = cart;
            _xml = xml;
            _cart.CarritoCambiado += OnCarritoCambiado;
        }

        private async void OnCarritoCambiado()
        {
            try
            {
                var result = await _xml.AddCart(_cart.Lineas);
                bool exito = result.AddCartResult.ResponseCode == 0;

                if (exito)
                {
                    _cart.Total = result.AddCartResult.TransactionTotals.Total;
                }
                //SincronizacionCompletada?.Invoke(exito, responseCode); // ← notifica a quien escuche
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[POS] Excepción: {ex.Message}");
                SincronizacionCompletada?.Invoke(false, -1);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _cart.CarritoCambiado -= OnCarritoCambiado;
                }
                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
