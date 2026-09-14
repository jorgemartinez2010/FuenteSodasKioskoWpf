using FuenteSodasKioskoWpf.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services
{
    public class KeyboardWedgeBarcodeService : IBarcodeScannerService
    {
        private readonly StringBuilder _buffer = new();
        private DateTime _lastKeyTime = DateTime.MinValue;
        private const int MaxGapMs = 40;
        private const int MinBarcodeLength = 4;

        public event Action<string>? BarcodeScanned;

        public void HandleTextInput(string text)
        {
            var now = DateTime.UtcNow;
            if ((now - _lastKeyTime).TotalMilliseconds > MaxGapMs)
                _buffer.Clear();

            _buffer.Append(text);
            _lastKeyTime = now;
        }

        public void HandleEnter()
        {
            if (_buffer.Length >= MinBarcodeLength)
                BarcodeScanned?.Invoke(_buffer.ToString());

            _buffer.Clear();
        }
    }
}
