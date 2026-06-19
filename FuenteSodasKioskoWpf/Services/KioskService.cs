using System;
using System.Windows;
using FuenteSodasKioskoWpf.Views;

namespace FuenteSodasKioskoWpf.Services;

/// <summary>
/// Salida de administrador del kiosko: una secuencia de toques en una esquina
/// oculta abre un diálogo de PIN; con el PIN correcto se autoriza el cierre.
/// </summary>
public class KioskService
{
    private int _taps;
    private DateTime _primerTap;

    /// <summary>Registra un toque en la esquina oculta; tras N toques pide el PIN.</summary>
    public void RegistrarTapEsquina()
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
        IntentarSalir();
    }

    /// <summary>Pide el PIN y, si es correcto, autoriza y cierra la app.</summary>
    public void IntentarSalir()
    {
        var dlg = new PinDialog { Owner = Application.Current.MainWindow };
        if (dlg.ShowDialog() != true) return;

        if (dlg.Pin == KioskConfig.PinSalida)
        {
            KioskConfig.SalidaAutorizada = true;
            Application.Current.Shutdown();
        }
        else
        {
            MessageBox.Show("PIN incorrecto. No se puede salir del kiosko.",
                "Salida", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
