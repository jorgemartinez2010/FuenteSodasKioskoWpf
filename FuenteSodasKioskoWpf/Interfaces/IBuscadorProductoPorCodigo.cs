using FuenteSodasKioskoWpf.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface IBuscadorProductoPorCodigo
    {
        Task<Producto?> BuscarAsync(string codigo);
    }
}
