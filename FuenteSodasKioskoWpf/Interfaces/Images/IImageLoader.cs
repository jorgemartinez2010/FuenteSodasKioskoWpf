using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.Interfaces.Images
{
    public interface IImageLoader
    {
        Task<ImageSource?> CargarDesdeRuta(string ruta);
    }
}
