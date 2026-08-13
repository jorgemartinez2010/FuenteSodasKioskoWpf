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

        private readonly SemaphoreSlim _semaforo = new(1, 1);
        private bool _pausado;

        public void Pausar() => _pausado = true;
        public void Reanudar() => _pausado = false;

        private bool _actualizacionPendiente;

        private async void OnCarritoCambiado()
        {
            if (_pausado) return;

            if (!_cart.Lineas.Any())
            {
                _cart.Total = 0m; // el carrito quedó vacío: reflejarlo también en el total
                return;
            }

            if (!await _semaforo.WaitAsync(0))
            {
                _actualizacionPendiente = true;
                return;
            }

            try
            {
                do
                {
                    _actualizacionPendiente = false;
                    var result = await _xml.AddCart(_cart.Lineas);
                    if (result.AddCartResult.ResponseCode == 0)
                        _cart.Total = result.AddCartResult.TransactionTotals.Total;
                }
                while (_actualizacionPendiente);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[POS] Excepción: {ex.Message}");
            }
            finally
            {
                _semaforo.Release();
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
