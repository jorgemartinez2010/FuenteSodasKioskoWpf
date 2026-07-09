using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FuenteSodasKioskoWpf.Services
{
    public class FocusGuardService
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        public void Iniciar()
        {
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(300)
            };
            timer.Tick += (s, e) => VerificarFoco();
            timer.Start();
        }

        private void VerificarFoco()
        {
            IntPtr hwnd = GetForegroundWindow();
            GetWindowThreadProcessId(hwnd, out uint pid);

            // Si la ventana en primer plano NO pertenece a nuestro proceso,
            // significa que algo externo tomó el foco (shell, otra app, etc).
            if (pid != (uint)Process.GetCurrentProcess().Id)
            {
                var ventanaPropia = ObtenerVentanaMasRelevante();
                ventanaPropia?.Activate();
            }
            // Si pid SÍ es nuestro proceso, no hacemos nada —
            // significa que el foco está en uno de nuestros propios diálogos,
            // y eso es válido, no hay que interferir.
        }

        private Window ObtenerVentanaMasRelevante()
        {
            // Prioriza cualquier diálogo propio visible; si no hay, MainWindow.
            foreach (Window w in Application.Current.Windows)
            {
                if (w.IsVisible && w != Application.Current.MainWindow)
                    return w;
            }
            return Application.Current.MainWindow;
        }
    }
}
