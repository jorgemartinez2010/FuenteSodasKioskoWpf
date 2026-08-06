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
    private int _taps;
    private DateTime _primerTap;
    private readonly IXMLService _xmlService;

    public KioskService(IXMLService xmlService)
    {
        _xmlService = xmlService;
    }
    /// <summary>Pide el PIN y, si es correcto, autoriza y cierra la app.</summary>
    public async Task IntentarSalirAsync()
    {
        var dlg = new PinDialog { Owner = Application.Current.MainWindow };
        if (dlg.ShowDialog() != true) return;

        if (dlg.Pin == KioskConfig.PinSalida)
        {
            try
            {
                var (requestId, responseCode) = await _xmlService.SignOffPOS();
                if (responseCode == 0)
                {
                    KioskConfig.SalidaAutorizada = true;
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
			KioskMessageBox.Show("Contraseña incorrecta. No se puede salir del kiosko.",
                "Salida", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
