using FuenteSodasKioskoWpf.Interfaces.Images;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.Services
{
    public class ImageResolverService : IImageResolverService
    {
        private readonly IImageCache _cache;
        private readonly IImageRepository _repo;
        private readonly IImageLoader _loader;
        private readonly SemaphoreSlim _semaforo = new(3); // máximo 3 descargas paralelas

        public ImageResolverService(IImageCache cache, IImageRepository repo, IImageLoader loader)
        {
            _cache = cache;
            _repo = repo;
            _loader = loader;
        }

        public async Task<ImageSource?> ResolverAsync(string upc, bool esCaja = false, CancellationToken token = default)
        {
            // 1. Caché en memoria — instantáneo
            if (_cache.TryGet(upc, out var cached)) return cached;

            // 2. Disco — sin descarga
            var ruta = await _repo.BuscarEnDisco(upc).ConfigureAwait(false);

            // 3. Descarga si no existe
            if (ruta is null)
            {
                await _semaforo.WaitAsync(token).ConfigureAwait(false);
                try
                {
                    // Doble check: otro hilo pudo haberla descargado mientras esperaba
                    if (_cache.TryGet(upc, out cached)) return cached;
                    ruta = await _repo.BuscarEnDisco(upc).ConfigureAwait(false)
                           ?? await _repo.DescargarYGuardar(upc, esCaja).ConfigureAwait(false);
                }
                finally { _semaforo.Release(); }
            }

            if (ruta is null) return null;

            // 4. Decodificar y guardar en caché
            var imagen = await _loader.CargarDesdeRuta(ruta).ConfigureAwait(false);
            if (imagen is not null) _cache.Set(upc, imagen);
            return imagen;
        }
        public async Task<ImageSource?> ResolverSubcategoriaAsync(
            string trigger,
            IEnumerable<string> upcsProductos,
            CancellationToken token = default)
        {
            // 1. Caché en memoria por trigger
            if (_cache.TryGet(trigger, out var cached)) return cached;

            // 2. Imagen propia del trigger en disco
            var rutaTrigger = await _repo.BuscarEnDiscoPorNombre(trigger).ConfigureAwait(false);
            if (rutaTrigger is not null)
            {
                var imagen = await _loader.CargarDesdeRuta(rutaTrigger).ConfigureAwait(false);
                if (imagen is not null)
                {
                    _cache.Set(trigger, imagen);
                    return imagen;
                }
            }

            // 3. Buscar en disco por UPCs — sin red todavía
            foreach (var upc in upcsProductos)
            {
                if (token.IsCancellationRequested) return null;

                var rutaUpc = await _repo.BuscarEnDisco(upc).ConfigureAwait(false);
                if (rutaUpc is null) continue;

                // Encontrada — copiar con nombre del trigger para la próxima vez
                var rutaCopiada = await _repo.CopiarConNombre(rutaUpc, trigger).ConfigureAwait(false);

                var imagen = await _loader.CargarDesdeRuta(rutaCopiada ?? rutaUpc).ConfigureAwait(false);
                if (imagen is not null)
                {
                    _cache.Set(trigger, imagen);
                    return imagen;
                }
            }

            // 4. Ninguno en disco — descarga el primer UPC que responda
            foreach (var upc in upcsProductos)
            {
                if (token.IsCancellationRequested) return null;

                var rutaDescargada = await _repo.DescargarYGuardar(upc, esCaja: false).ConfigureAwait(false);
                if (rutaDescargada is null) continue;

                // Guardar también con nombre del trigger
                var rutaTriggerFinal = await _repo.CopiarConNombre(rutaDescargada, trigger).ConfigureAwait(false);

                var imagen = await _loader.CargarDesdeRuta(rutaTriggerFinal ?? rutaDescargada).ConfigureAwait(false);
                if (imagen is not null)
                {
                    _cache.Set(trigger, imagen);
                    return imagen;
                }
            }

            return null;
        }
        public void PrecargarEnBackground(IEnumerable<string> upcs, CancellationToken token)
        {
            // Fire-and-forget intencional — precarga sin bloquear
            _ = Task.Run(async () =>
            {
                foreach (var upc in upcs)
                {
                    if (token.IsCancellationRequested) break;
                    await ResolverAsync(upc, token: token).ConfigureAwait(false);
                }
            }, token);
        }
    }
}
