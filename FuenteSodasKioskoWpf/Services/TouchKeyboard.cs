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
        [DllImport("user32.dll")]
        private static extern IntPtr GetDesktopWindow();

        private bool _isVisible = false; // 👈 estado que controlamos nosotros

        public void Show()
        {
            if (!_isVisible)
            {
                InvokeToggle();
                _isVisible = true;
            }
        }

        public void Hide()
        {
            if (_isVisible)
            {
                InvokeToggle();
                _isVisible = false;
            }
        }

        private void InvokeToggle()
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
                Process.Start(new ProcessStartInfo { FileName = "TabTip.exe", UseShellExecute = true });
            }
        }

        public void KillProcess()
        {
            var targets = new[] { "TextInputHost", "TabTip" };
            foreach (var name in targets)
            {
                foreach (var proc in Process.GetProcessesByName(name))
                {
                    try { proc.Kill(); } catch { }
                }
            }
            _isVisible = false; // 👈 resetea el estado si forzaste el kill
        }
    }
}