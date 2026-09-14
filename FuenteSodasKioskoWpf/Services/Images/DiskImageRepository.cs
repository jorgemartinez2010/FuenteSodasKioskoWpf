using FuenteSodasKioskoWpf.Interfaces.Images;
using FuenteSodasKioskoWpf.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services.Images
{
    public class DiskImageRepository : IImageRepository
    {
        private static readonly string[] _extensiones = [".png", ".jpg", ".jpeg", ".bmp"];
        private readonly string _carpeta;
        private readonly PosSettings _posSettings;
        private readonly HttpClient _httpClient;
        private readonly ConcurrentDictionary<string, Task<string?>> _descargasEnCurso = new();
        public DiskImageRepository(IOptions<DiskImageOptions> options)
        {
            _carpeta = options.Value.Carpeta;
            Directory.CreateDirectory(_carpeta);
            _posSettings = options.Value.PosSettings; // ?? throw new ArgumentNullException(nameof(options.Value.PosSettings), "PosSettings no puede ser nulo.");
            // Handler propio — garantiza AllowAutoRedirect = false sin depender de DI
            _httpClient = new HttpClient(new HttpClientHandler
            {
                AllowAutoRedirect = false
            });
        }

        public Task<string?> BuscarEnDisco(string upc)
        {
            string upc14 = upc.PadLeft(14, '0');
            foreach (var ext in _extensiones)
            {
                string ruta = Path.Combine(_carpeta, upc14 + ext);
                if (File.Exists(ruta)) return Task.FromResult<string?>(ruta);
            }
            return Task.FromResult<string?>(null);
        }

        public async Task<string?> DescargarYGuardar(string upc, bool esCaja)
        {
            // tu lógica actual de descarga aquí
            return await DescargarImagenAsync(upc, esCaja).ConfigureAwait(false);
        }
        private Task<string?> DescargarImagenAsync(string clave, bool esCaja)
        {
            string upc14 = clave.PadLeft(14, '0');

            // Si ya hay una descarga en curso para este UPC, reutilizar esa tarea
            return _descargasEnCurso.GetOrAdd(upc14, _ => DescargarInternoAsync(upc14));
        }

        private async Task<string?> DescargarInternoAsync(string upc14)
        {
            try
            {
                var IpSit = _posSettings.IpSitCasaLey;
                Debug.WriteLine($"[Descarga] Iniciando descarga para {upc14} desde {IpSit}");
                string urlImagen = $"http://{IpSit}/imgcontent/{upc14}/{upc14}.1.jpg";
                string rutaLocal = Path.Combine(_carpeta, $"{upc14}.jpg");

                Debug.WriteLine($"[Descarga] GET → {urlImagen}");

                var response = await _httpClient.GetAsync(urlImagen,
                                   HttpCompletionOption.ResponseHeadersRead);

                Debug.WriteLine($"[Descarga] StatusCode: {response.StatusCode} | " +
                                $"Location: {response.Headers.Location?.ToString() ?? "ninguna"}");

                // Ahora sí llegamos aquí porque AllowAutoRedirect = false
                if (response.StatusCode is HttpStatusCode.Redirect
                                         or HttpStatusCode.MovedPermanently
                                         or HttpStatusCode.Found
                                         or HttpStatusCode.SeeOther)
                {
                    if (response.Headers.Location is null) return null;

                    var location = response.Headers.Location.ToString();

                    // Sin imagen propia en el servidor
                    if (location.Contains("Empty.SCO.jpg", StringComparison.OrdinalIgnoreCase))
                    {
                        Debug.WriteLine($"[Descarga] {upc14} → sin imagen propia, descargando imagen Empty");
                        string urlCorregida = response.Headers.Location.IsAbsoluteUri
                        ? location.Replace("infqasdbcdd02", IpSit,
                                           StringComparison.OrdinalIgnoreCase)
                        : $"http://{IpSit}{location}";
                        Debug.WriteLine($"[Descarga] Redirigido → {urlCorregida}");
                        response = await _httpClient.GetAsync(urlCorregida);
                    }
                }

                if (!response.IsSuccessStatusCode)
                {
                    Debug.WriteLine($"[Descarga] HTTP {response.StatusCode} para {upc14}");
                    return null;
                }

                byte[] bytes = await response.Content.ReadAsByteArrayAsync();

                if (!EsImagenValida(bytes))
                {
                    Debug.WriteLine($"[Descarga] {upc14} → respuesta no es imagen válida, descartando");
                    return null;
                }

                await File.WriteAllBytesAsync(rutaLocal, bytes);
                Debug.WriteLine($"[Descarga] Guardada → {rutaLocal}");
                return rutaLocal;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Descarga] Error {upc14}: {ex.Message}");
                return null;
            }
            finally
            {
                _descargasEnCurso.TryRemove(upc14, out _);
            }
        }
        private static bool EsImagenValida(byte[] bytes)
        {
            if (bytes.Length < 4) return false;

            // JPG: FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
                return true;

            // PNG: 89 50 4E 47
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return true;

            // BMP: 42 4D
            if (bytes[0] == 0x42 && bytes[1] == 0x4D)
                return true;

            System.Diagnostics.Debug.WriteLine(
                $"[Validación] No es imagen. Bytes: " +
                $"{bytes[0]:X2} {bytes[1]:X2} {bytes[2]:X2} {bytes[3]:X2}");
            return false;
        }
        public Task<string?> BuscarEnDiscoPorNombre(string nombre)
        {
            string nombreLimpio = LimpiarNombre(nombre);
            foreach (var ext in _extensiones)
            {
                string ruta = Path.Combine(_carpeta, nombreLimpio + ext);
                if (File.Exists(ruta)) return Task.FromResult<string?>(ruta);
            }
            return Task.FromResult<string?>(null);
        }

        public async Task<string?> CopiarConNombre(string rutaOrigen, string nombre)
        {
            string nombreLimpio = LimpiarNombre(nombre);
            string ext = Path.GetExtension(rutaOrigen);
            string rutaDestino = Path.Combine(_carpeta, nombreLimpio + ext);

            await Task.Run(() => File.Copy(rutaOrigen, rutaDestino, overwrite: true));
            Debug.WriteLine($"[DiskImageRepository] Copiada → {rutaDestino}");
            return rutaDestino;
        }

        // Evita caracteres inválidos en nombres de archivo
        private static string LimpiarNombre(string nombre) =>
            string.Concat(nombre.Split(Path.GetInvalidFileNameChars()));
    }
}
