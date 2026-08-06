using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.Interfaces.Images
{
    public interface IImageCache
    {
        bool TryGet(string upc, out ImageSource? imagen);
        void Set(string upc, ImageSource imagen);
    }
}
