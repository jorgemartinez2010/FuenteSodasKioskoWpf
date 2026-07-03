using FuenteSodasKioskoWpf.Models.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface ICallbackHandler
    {
        Task<string> ManejarAsync(CallbackRequestBody callback);
        void CerrarVentana();
    }
}
