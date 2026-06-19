using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface IXMLService
    {
        Task<string> EnviarPagoAsync();
    }
}
