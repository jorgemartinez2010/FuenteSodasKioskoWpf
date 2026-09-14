using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services
{
    public class CategoriasService : ICategoriasService
    {
        private readonly IMenuRepository _menuRepository; // o el que uses para consultar SQL
        private readonly PosSettings _posSettings;
        private readonly SemaphoreSlim _semaphore = new(1, 1);
        private List<POSCodeMenuButton>? _cache;

        public CategoriasService(IMenuRepository menuRepository, PosSettings posSettings)
        {
            _menuRepository = menuRepository;
            _posSettings = posSettings;
        }

        public async Task<IReadOnlyList<POSCodeMenuButton>> ObtenerCategoriasAsync()
        {
            if (_cache != null)
                return _cache;

            await _semaphore.WaitAsync();
            try
            {
                // Doble verificación: otra llamada pudo haber llenado el cache
                // mientras esperábamos el semáforo.
                if (_cache == null)
                {
                    var result = await _menuRepository.GetCategoriesAndSubCategories(2, "");
                    var opciones = _posSettings.CategoriasParaMostrar.Split(',');

                    _cache = result.IsSuccess
                        ? result.Data.Where(c => opciones.Contains(c.BTransKey)).ToList()
                        : new List<POSCodeMenuButton>();
                }
            }
            finally
            {
                _semaphore.Release();
            }

            return _cache;
        }
    }
}
