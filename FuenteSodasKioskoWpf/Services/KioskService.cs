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
    /// <summary>Registra un toque en la esquina oculta; tras N toques pide el PIN.</summary>
    public async Task RegistrarTapEsquina()
    {
        var ahora = DateTime.Now;
        if ((ahora - _primerTap).TotalSeconds > 3)
        {
            _taps = 0;
            _primerTap = ahora;
        }
        _taps++;

        if (_taps < KioskConfig.TapsParaSalir) return;
        _taps = 0;
        await IntentarSalirAsync();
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
            MessageBox.Show("PIN incorrecto. No se puede salir del kiosko.",
                "Salida", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
