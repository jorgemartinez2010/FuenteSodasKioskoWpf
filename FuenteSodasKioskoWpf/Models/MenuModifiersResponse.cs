using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Models
{
    public class MenuModifiersResponse
    {
        public List<POSMenuFuenteSodasCab> Headers { get; set; }
        public List<POSMenuFuenteSodasDet> Options { get; set; }
    }
}
