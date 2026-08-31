using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FuenteSodasKioskoWpf.Services;

/// <summary>
/// Registro de errores y manejadores globales. Ante un fallo, deja el detalle en
/// un archivo de log e intenta mostrarlo en pantalla en vez de cerrar en silencio.
/// </summary>
public static class AppLog
{
    public static string RutaLog =>
        //Path.Combine(
        //    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        //    "FuenteSodasKiosko", "errores_kiosko.log");
        Path.Combine(
                AppContext.BaseDirectory,
                "logs", "errores_kiosko.log");
    public static void Registrar(string contexto, Exception ex)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(RutaLog)!);
            var sb = new StringBuilder();
            sb.AppendLine("=======================================");
            sb.AppendLine($"Fecha:    {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Contexto: {contexto}");
            sb.AppendLine(ex.ToString());
            sb.AppendLine();
            File.AppendAllText(RutaLog, sb.ToString());
        }
        catch { /* el logger nunca debe lanzar */ }
    }
    public static void Registrar(string contexto, string mensaje)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(RutaLog)!);
            var sb = new StringBuilder();
            sb.AppendLine("=======================================");
            sb.AppendLine($"Fecha:    {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Contexto: {contexto}");
            sb.AppendLine(mensaje);
            sb.AppendLine();
            File.AppendAllText(RutaLog, sb.ToString());
        }
        catch { /* el logger nunca debe lanzar */ }
    }
    /// <summary>Registra manejadores globales de excepciones no controladas.</summary>
    public static void RegistrarManejadoresGlobales()
    {
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                Registrar("AppDomain.UnhandledException", ex);
                MostrarEnPantalla(ex);
            }
        };

        TaskScheduler.UnobservedTaskException += (s, e) =>
        {
            Registrar("TaskScheduler.UnobservedTaskException", e.Exception);
            e.SetObserved();
        };
    }

    /// <summary>Muestra el error en pantalla (en el hilo de UI).</summary>
    public static void MostrarEnPantalla(Exception ex)
    {
        try
        {
            var app = Application.Current;
            if (app is null) return;
            app.Dispatcher.Invoke(() =>
                KioskMessageBox.Show(
                    $"{ex.Message}\n\nEl detalle técnico se guardó en:\n{RutaLog}",
                    "Ocurrió un error", MessageBoxButton.OK, MessageBoxImage.Error));
        }
        catch { /* si no hay UI, el log ya tiene el detalle */ }
    }
}
