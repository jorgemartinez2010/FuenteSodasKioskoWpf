using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Http;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FuenteSodasKioskoWpf.Services;

public class ImageService
{
    private readonly string _carpeta;
    private readonly string _connectionString;
    private readonly TimeSpan _expiracion;

    // ✅ HttpClient estático — una sola instancia para toda la app
    private static readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
    {
        AllowAutoRedirect = false
    })
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    // ✅ Evita descargar el mismo UPC dos veces en paralelo
    private readonly ConcurrentDictionary<string, Task<string?>> _descargasEnCurso = new();

    public string CarpetaImagenes => _carpeta;

    public ImageService(string connectionString, IConfiguration? config = null)
    {
        _carpeta = Path.Combine(AppContext.BaseDirectory, "imagenes_productos");
        _connectionString = connectionString;
        Directory.CreateDirectory(_carpeta);

        int minutos = config?.GetValue<int>("ImagenesConfig:ExpiracionMinutos") ?? 100;
        _expiracion = TimeSpan.FromMinutes(minutos);

        System.Diagnostics.Debug.WriteLine($"[ImageService] Carpeta: {_carpeta}");
    }

    // ── Métodos públicos ──────────────────────────────────────────────

    public ImageSource? ImagenProducto(string upc) => Resolver(upc);
    public ImageSource? ImagenSubcategoria(string trigger) => Resolver(trigger);

    public Task<ImageSource?> ImagenProductoAsync(string upc, bool esCaja = false)
        => ResolverAsync(upc, esCaja);

    public Task<ImageSource?> ImagenSubcategoriaAsync(
        string trigger, IEnumerable<string> upcsProductos, bool esCaja = false)
        => ResolverSubcategoriaAsync(trigger, upcsProductos, esCaja);

    public void LimpiarCache()
    {
        foreach (var archivo in Directory.GetFiles(_carpeta, "*.jpg")
                                         .Concat(Directory.GetFiles(_carpeta, "*.png")))
            File.Delete(archivo);

        System.Diagnostics.Debug.WriteLine("[ImageService] Caché limpiada.");
    }

    // ── Lógica interna ────────────────────────────────────────────────

    private bool ImagenExpirada(string rutaLocal)
    {
        if (!File.Exists(rutaLocal)) return false;
        return DateTime.Now - File.GetLastWriteTime(rutaLocal) > _expiracion;
    }

    // Síncrono — solo disco, sin red
    private ImageSource? Resolver(string clave)
    {
        foreach (var ext in new[] { ".png", ".jpg", ".jpeg", ".bmp" })
        {
            string ruta = Path.Combine(_carpeta, clave + ext);
            if (!File.Exists(ruta)) continue;
            return CargarBitmap(ruta);
        }
        return null;
    }

    // Async — disco primero, descarga si no existe o expiró
    private async Task<ImageSource?> ResolverAsync(string clave, bool esCaja)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();

        foreach (var ext in new[] { ".png", ".jpg", ".jpeg", ".bmp" })
        {
            string ruta = Path.Combine(_carpeta, clave + ext);
            if (!File.Exists(ruta)) continue;
            if (ImagenExpirada(ruta)) { File.Delete(ruta); break; }

            sw.Stop();
            System.Diagnostics.Debug.WriteLine(
                $"[Resolver] {clave} → local en {sw.ElapsedMilliseconds}ms");
            return CargarBitmap(ruta);
        }

        sw.Stop();
        System.Diagnostics.Debug.WriteLine(
            $"[Resolver] {clave} → no local ({sw.ElapsedMilliseconds}ms) → descargando");

        string? rutaDescargada = await DescargarImagenAsync(clave, esCaja);
        if (rutaDescargada == null) return null;
        return CargarBitmap(rutaDescargada);
    }

    private async Task<ImageSource?> ResolverSubcategoriaAsync(
        string trigger, IEnumerable<string> upcsProductos, bool esCaja = false)
    {
        // 1. Imagen propia de la subcategoría en disco
        foreach (var ext in new[] { ".png", ".jpg", ".jpeg", ".bmp" })
        {
            string ruta = Path.Combine(_carpeta, trigger + ext);
            if (!File.Exists(ruta)) continue;
            if (ImagenExpirada(ruta)) { File.Delete(ruta); break; }

            System.Diagnostics.Debug.WriteLine($"[Sub] {trigger} → imagen local encontrada");
            return CargarBitmap(ruta);
        }

        // 2. Primera imagen de producto ya descargada en disco
        foreach (var upc in upcsProductos)
        {
            string upc14 = upc.PadLeft(14, '0');
            foreach (var ext in new[] { ".png", ".jpg", ".jpeg", ".bmp" })
            {
                string ruta = Path.Combine(_carpeta, upc14 + ext);
                if (!File.Exists(ruta)) continue;
                if (ImagenExpirada(ruta)) { File.Delete(ruta); break; }

                string rutaSub = Path.Combine(_carpeta, $"{trigger}.jpg");
                File.Copy(ruta, rutaSub, overwrite: true);
                System.Diagnostics.Debug.WriteLine(
                    $"[Sub] {trigger} → copiada desde producto {upc14}");
                return CargarBitmap(rutaSub);
            }
        }

        // 3. Descargar la primera que responda y copiarla como imagen de la subcategoría
        foreach (var upc in upcsProductos)
        {
            string? rutaDescargada = await DescargarImagenAsync(upc, esCaja);
            if (rutaDescargada == null) continue;

            string rutaSub = Path.Combine(_carpeta, $"{trigger}.jpg");
            File.Copy(rutaDescargada, rutaSub, overwrite: true);
            System.Diagnostics.Debug.WriteLine(
                $"[Sub] {trigger} → asignada desde descarga de {upc}");
            return CargarBitmap(rutaSub);
        }

        System.Diagnostics.Debug.WriteLine($"[Sub] {trigger} → sin imagen disponible");
        return null;
    }

    // ── Descarga ──────────────────────────────────────────────────────

    private Task<string?> DescargarImagenAsync(string clave, bool esCaja)
    {
        string upc14 = clave.PadLeft(14, '0');

        // ✅ Si ya hay una descarga en curso para este UPC, reutilizar esa tarea
        return _descargasEnCurso.GetOrAdd(upc14, _ => DescargarInternoAsync(upc14));
    }

    private async Task<string?> DescargarInternoAsync(string upc14)
    {
        try
        {
            string urlImagen = $"http://192.168.248.41/imgcontent/{upc14}/{upc14}.1.jpg";
            string rutaLocal = Path.Combine(_carpeta, $"{upc14}.jpg");

            System.Diagnostics.Debug.WriteLine($"[Descarga] GET → {urlImagen}");

            var response = await _httpClient.GetAsync(urlImagen,
                               HttpCompletionOption.ResponseHeadersRead);

            System.Diagnostics.Debug.WriteLine(
                $"[Descarga] StatusCode: {response.StatusCode} | " +
                $"Location: {response.Headers.Location?.ToString() ?? "ninguna"}");

            if (response.Headers.Location != null)
            {
                var location = response.Headers.Location.ToString();

                string urlCorregida = response.Headers.Location.IsAbsoluteUri
                    ? location.Replace("infqasdbcdd02", "192.168.248.41",
                                       StringComparison.OrdinalIgnoreCase)
                    : $"http://192.168.248.41{location}";

                if (location.Contains("Empty.SCO.jpg", StringComparison.OrdinalIgnoreCase))
                    System.Diagnostics.Debug.WriteLine(
                        $"[Descarga] {upc14} → sin imagen propia, usando Empty");

                response = await _httpClient.GetAsync(urlCorregida);
            }

            if (!response.IsSuccessStatusCode)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Descarga] HTTP {response.StatusCode} para {upc14}");
                return null;
            }

            byte[] bytes = await response.Content.ReadAsByteArrayAsync();

            // ✅ Validar que sean bytes de imagen real antes de guardar
            if (!EsImagenValida(bytes))
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Descarga] {upc14} → respuesta no es imagen válida, descartando");
                return null;
            }

            await File.WriteAllBytesAsync(rutaLocal, bytes);
            System.Diagnostics.Debug.WriteLine($"[Descarga] Guardada → {rutaLocal}");
            return rutaLocal;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Descarga] Error {upc14}: {ex.Message}");
            return null;
        }
        finally
        {
            // ✅ Limpiar del diccionario al terminar para no acumular tareas completadas
            _descargasEnCurso.TryRemove(upc14, out _);
        }
    }

    // ✅ Verifica magic bytes para confirmar que el archivo es imagen real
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

    private static ImageSource? CargarBitmap(string ruta)
    {
        try
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(ruta, UriKind.Absolute);
            bmp.DecodePixelWidth = 200; // ✅ Limita tamaño en memoria
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }
        catch
        {
            return null;
        }
    }

    // Mantenido por si lo necesitas en el futuro
    private async Task<string?> ObtenerUrlBaseAsync(bool esCaja)
    {
        if (string.IsNullOrEmpty(_connectionString)) return null;

        string query = esCaja
            ? @"SELECT val_large FROM lookup (NOLOCK) 
                WHERE col_name = 'ImagenesFuenteSoda' AND lookup_code = '1'"
            : @"SELECT val_large FROM lookup (NOLOCK) 
                WHERE col_name = 'ImagenesFuenteSoda' AND lookup_code = '1' AND id_grupo = 0";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        var result = await command.ExecuteScalarAsync();
        return result?.ToString();
    }
}