using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface IBuscadorProductoPorCodigo
    {
        Task<AddItemGrabGoResponse?> BuscarAsync(string codigo);
    }
}
