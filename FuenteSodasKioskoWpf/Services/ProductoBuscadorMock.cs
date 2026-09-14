using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services
{
    public class ProductoBuscadorMock : IBuscadorProductoPorCodigo
    {
        public Task<Producto?> BuscarAsync(string codigo)
        {
            // temporal: simula encontrado/no encontrado para probar el modal
            var encontrado = codigo.Length >= 4; // criterio arbitrario de prueba
            return Task.FromResult(encontrado ? new Producto { Description = "Producto de prueba" } : null);
        }
    }
}
