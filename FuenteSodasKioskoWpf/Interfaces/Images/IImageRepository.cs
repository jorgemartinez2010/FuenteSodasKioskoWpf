using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces.Images
{
    public interface IImageRepository
    {
        Task<string?> BuscarEnDisco(string upc);           // devuelve ruta o null
        Task<string?> DescargarYGuardar(string upc, bool esCaja); // descarga y devuelve ruta
        Task<string?> BuscarEnDiscoPorNombre(string nombre);        // busca por trigger
        Task<string?> CopiarConNombre(string rutaOrigen, string nombre); // guarda con nombre del trigger
    }
}
