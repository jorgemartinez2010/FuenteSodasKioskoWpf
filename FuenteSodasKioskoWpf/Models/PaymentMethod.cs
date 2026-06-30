using FuenteSodasKioskoWpf.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Models
{
    public record PaymentMethod(
        PayStatus? EstadoProcesando,
        Func<Task<(int RequestID, int ResponseCode)>> Ejecutar,
        string MensajeError
    );
}
