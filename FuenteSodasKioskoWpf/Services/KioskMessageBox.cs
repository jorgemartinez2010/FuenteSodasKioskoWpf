using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FuenteSodasKioskoWpf.Services
{
    public static class KioskMessageBox
    {
        public static MessageBoxResult Show(string mensaje, string titulo = "",
            MessageBoxButton boton = MessageBoxButton.OK,
            MessageBoxImage icono = MessageBoxImage.None)
        {
            var owner = ObtenerVentanaActiva();
            return MessageBox.Show(owner, mensaje, titulo, boton, icono);
        }

        private static Window ObtenerVentanaActiva()
        {
            // Prioriza la ventana propia que esté activa (un diálogo tuyo abierto),
            // si no hay ninguna, usa el MainWindow.
            foreach (Window w in Application.Current.Windows)
            {
                if (w.IsActive) return w;
            }
            return Application.Current.MainWindow;
        }
    }
}
