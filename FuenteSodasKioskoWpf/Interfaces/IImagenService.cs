using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface IImagenService
    {
        Task<string?> ObtenerRutaImagenAsync(string upc, bool esCaja = false);
    }
}
