using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FuenteSodasKioskoWpf.Services
{
    public static class XmlLogger
    {
        private static readonly string _ruta = Path.Combine(
            AppContext.BaseDirectory, "logs", $"xml_{DateTime.Now:yyyy-MM-dd}.txt"
        );
        private static readonly object _lock = new();
        public static void Log(string titulo, string mensaje)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);
                lock (_lock)
                {
                    File.AppendAllText(_ruta,
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] ── {titulo} ──────V3.1.0────────────{Environment.NewLine}" +
                        $"{mensaje}{Environment.NewLine}{Environment.NewLine}"
                    );
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Logger] Error escribiendo log: {ex.Message}");
            }
        }
        public static void Log(string titulo, XDocument xml)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);
                lock (_lock)
                {
                    File.AppendAllText(_ruta,
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] ── {titulo} ───────V3.1.0───────────{Environment.NewLine}" +
                        $"{xml.ToString()}{Environment.NewLine}{Environment.NewLine}"
                    );
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Logger] Error escribiendo log: {ex.Message}");
            }
        }
        public static void LogError(string mensaje, Exception ex)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);
                lock (_lock)
                {
                    File.AppendAllText(_ruta,
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] ── ERROR ────────V3.1.0──────────{Environment.NewLine}" +
                        $"{mensaje}{Environment.NewLine}" +
                        $"{ex.Message}{Environment.NewLine}{Environment.NewLine}"
                    );
                }
            }
            catch (Exception logEx)
            {
                // Se ignora cualquier excepción al escribir el log de error para evitar bucles de fallo de logging.
                Debug.WriteLine($"[Logger] Error escribiendo log de error: {logEx.Message}");
            }
        }
    }
}
