using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Models
{
    public class DiskImageOptions
    {
        public string Carpeta { get; set; } = string.Empty;
        public PosSettings? PosSettings { get; set; }
    }
}

