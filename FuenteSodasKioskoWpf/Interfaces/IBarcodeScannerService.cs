using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface IBarcodeScannerService
    {
        event Action<string> BarcodeScanned;
        void HandleTextInput(string text);
        void HandleEnter();
    }
}
