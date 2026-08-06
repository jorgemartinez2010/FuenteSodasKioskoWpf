using FuenteSodasKioskoWpf.Interfaces.Images;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FuenteSodasKioskoWpf.Services.Images
{
    public class WpfBitmapLoader : IImageLoader
    {
        public Task<ImageSource?> CargarDesdeRuta(string ruta)
            => Task.Run<ImageSource?>(() =>
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(ruta, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad; // ← libera el archivo inmediatamente
                bitmap.EndInit();
                bitmap.Freeze();  // ← CRÍTICO: permite usar en hilo UI sin marshal
                return bitmap;
            });
    }
}
