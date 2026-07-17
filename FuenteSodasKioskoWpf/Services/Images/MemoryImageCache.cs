using FuenteSodasKioskoWpf.Interfaces.Images;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.Services.Images
{
    public class MemoryImageCache : IImageCache
    {
        private readonly ConcurrentDictionary<string, ImageSource> _cache = new();

        public bool TryGet(string upc, out ImageSource? imagen)
        {
            var found = _cache.TryGetValue(upc, out var img);
            imagen = img;
            return found;
        }

        public void Set(string upc, ImageSource imagen) => _cache[upc] = imagen;
    }
}
