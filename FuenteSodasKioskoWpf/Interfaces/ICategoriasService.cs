using FuenteSodasKioskoWpf.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface ICategoriasService
    {
        Task<IReadOnlyList<POSCodeMenuButton>> ObtenerCategoriasAsync();
    }
}
