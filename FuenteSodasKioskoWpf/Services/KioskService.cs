using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.ViewModels;
using FuenteSodasKioskoWpf.Views;
using System;
using System.Diagnostics;
using System.Windows;

namespace FuenteSodasKioskoWpf.Services;

/// <summary>
/// Salida de administrador del kiosko: una secuencia de toques en una esquina
/// oculta abre un diálogo de PIN; con el PIN correcto se autoriza el cierre.
/// </summary>
public class KioskService
{
    private readonly IXMLService _xmlService;
    private readonly ITouchKeyboardService _touchKeyboardService;

    public KioskService(IXMLService xmlService, ITouchKeyboardService touchKeyboardService)
    {
        _xmlService = xmlService;
        _touchKeyboardService = touchKeyboardService;
    }
    /// <summary>Pide el PIN y, si es correcto, autoriza y cierra la app.</summary>
    public async Task IntentarSalirAsync()
    {
        var dlg = new PinDialog { Owner = Application.Current.MainWindow };

        _touchKeyboardService.Show();
        bool? result;
        try
        {
            result = dlg.ShowDialog();
        }
        finally
        {
            _touchKeyboardService.Hide(); // o KillProcess() si Hide() no basta en tu equipo
        }

        if (result != true) return;

        if (dlg.Pin == KioskConfig.PinSalida)
        {
            try
            {
                var (requestId, responseCode) = await _xmlService.SignOffPOS();
                if (responseCode == 0)
                {
                    KioskConfig.SalidaAutorizada = true;
                    _touchKeyboardService.KillProcess();
                    Application.Current.Shutdown();
                }
                else
                    Debug.WriteLine($"Error en Login: {responseCode}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Excepción en LoadAsync: {ex.Message}");
            }
        }
        else
        {
            _touchKeyboardService.KillProcess();
            KioskMessageBox.Show("Contraseña incorrecta. No se puede salir del kiosko.",
                "Salida", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
