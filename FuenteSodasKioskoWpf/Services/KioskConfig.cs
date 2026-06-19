namespace FuenteSodasKioskoWpf.Services;

/// <summary>
/// Configuración del MODO KIOSKO. Ajusta estos valores según el despliegue.
/// En DESARROLLO conviene PantallaCompleta=false y BloquearSalida=false.
/// </summary>
public static class KioskConfig
{
    /// <summary>Arranca a pantalla completa (sin bordes, maximizado, al frente).</summary>
    public static bool PantallaCompleta = false;

    /// <summary>Impide cerrar la ventana (botón X / Alt+F4).</summary>
    public static bool BloquearSalida = false;

    /// <summary>PIN para la salida de administrador.</summary>
    public static string PinSalida = "1234";

    /// <summary>Toques en la esquina oculta para invocar la salida.</summary>
    public static int TapsParaSalir = 5;

    /// <summary>Bandera interna: se autorizó la salida con el PIN correcto.</summary>
    public static bool SalidaAutorizada;
}
