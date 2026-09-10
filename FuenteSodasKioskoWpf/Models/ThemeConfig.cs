using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Models
{
    public class ThemeConfig
    {
        public string NombreNegocio { get; set; }
        public string TemaNombre { get; set; }
        public string LogoPath { get; set; }
        public string TituloBienvenida { get; set; }
        public string SubtituloBienvenida { get; set; }
        public string EsloganPie { get; set; }
        public string NombreNegocioExtendido { get; set; }
    }
}
