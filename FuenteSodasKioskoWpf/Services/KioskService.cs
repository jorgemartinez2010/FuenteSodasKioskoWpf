using FuenteSodasKioskoWpf.Enums;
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
    public async Task<SignOffResult> IntentarSalirAsync()
    {
        var dlg = new PinDialog
        {
            Owner = Application.Current.MainWindow
        };

        _touchKeyboardService.Show();

        bool? result;
        try
        {
            result = dlg.ShowDialog();
        }
        finally
        {
            _touchKeyboardService.Hide();
        }

        if (result != true)
            return SignOffResult.Cancelada;

        if (dlg.Pin != KioskConfig.PinSalida)
        {
            KioskMessageBox.Show(
                "Contraseña incorrecta. No se puede salir del kiosko.",
                "Salida",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return SignOffResult.PinIncorrecto;
        }

        try
        {
            var responseCode = await _xmlService.SignOffPOS();

            if (responseCode != 0)
            {
                KioskMessageBox.Show(
                    $"El POS no pudo cerrar sesión. Dio como Response Code: {responseCode}");

                return SignOffResult.ErrorCierrePOS;
            }

            AutorizarSalida();

            return SignOffResult.Exitosa;
        }
        catch (Exception ex)
        {
            KioskMessageBox.Show(
                ex.Message,
                "Ocurrió un error al intentar salir del POS",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return SignOffResult.ErrorCierrePOS;
        }
    }

    private static void AutorizarSalida()
    {
        KioskConfig.SalidaAutorizada = true;
    }
}
