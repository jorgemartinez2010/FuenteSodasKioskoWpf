using FuenteSodasKioskoWpf.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services
{
    public interface ITouchKeyboardService
    {
        void Show();
        void Hide();
        void KillProcess();
    }

    public class TouchKeyboardService : ITouchKeyboardService
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_HIDE = 0;
        private const string TouchKeyboardWindowClass = "IPTip_Main_Window";

        public void Show()
        {
            try
            {
                var uiHostNoLaunch = new UIHostNoLaunch();
                var tipInvocation = (ITipInvocation)uiHostNoLaunch;
                tipInvocation.Toggle(GetDesktopWindow());
                Marshal.ReleaseComObject(uiHostNoLaunch);
            }
            catch (COMException)
            {
                // Si falla el COM (raro, pero pasa en algunos builds de Win11),
                // fallback a lanzar el proceso directamente.
                Process.Start(new ProcessStartInfo
                {
                    FileName = "TabTip.exe",
                    UseShellExecute = true
                });
            }
        }

        public void Hide()
        {
            var hwnd = FindWindow(TouchKeyboardWindowClass, null);
            if (hwnd != IntPtr.Zero)
            {
                ShowWindow(hwnd, SW_HIDE);
            }
        }
        public void KillProcess()
        {
            var targets = new[] { "TextInputHost", "TabTip" };

            foreach (var name in targets)
            {
                foreach (var proc in Process.GetProcessesByName(name))
                {
                    try
                    {
                        proc.Kill();
                    }
                    catch
                    {
                        // Ignorar si ya terminó o no hay permisos
                    }
                }
            }
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetDesktopWindow();
    }
}