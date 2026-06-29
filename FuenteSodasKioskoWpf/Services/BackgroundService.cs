using FuenteSodasKioskoWpf.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FuenteSodasKioskoWpf.Services
{
    public class BackgroundService
    {
        private readonly BackgroundSettings _settings;

        public BackgroundService(IConfiguration config)
        {
            _settings = config.GetSection("Backgrounds").Get<BackgroundSettings>()
                        ?? new BackgroundSettings();
        }

        public ImageBrush? GetBackgroundBrushWindows(string windowName)
        {
            if (!_settings.Windows.TryGetValue(windowName, out var fileName))
                return null;

            var imagePath = Path.Combine(_settings.ImagesFolder, fileName);

            if (!File.Exists(imagePath))
                return null;

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();

            return new ImageBrush(bitmap)
            {
                Stretch = Enum.Parse<Stretch>(_settings.StretchMode)
            };
        }
        public ImageBrush? GetBackgroundBrush(string key)
        {
            if (!_settings.Backgrounds.TryGetValue(key, out var fileName))
                return null;

            var imagePath = Path.Combine(_settings.ImagesFolder, fileName);

            if (!File.Exists(imagePath))
                return null;

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();

            return new ImageBrush(bitmap)
            {
                Stretch = Enum.Parse<Stretch>(_settings.StretchMode)
            };
        }

    }
}
