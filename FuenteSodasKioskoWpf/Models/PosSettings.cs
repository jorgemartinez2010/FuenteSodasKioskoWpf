using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Models
{
    public class PosSettings
    {
        public int TimeoutPagoTarjetaSegundos { get; set; }
        public int TiempoEsperaInicioSesionSegundos { get; set; }
        public string IpSitCasaLey { get; set; }
        public string CategoriasParaMostrar { get; set; }
    }

}
