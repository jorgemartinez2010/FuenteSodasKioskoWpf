using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FuenteSodasKioskoWpf.Models
{
    public class POSMenuFuenteSodasCab
    {
        public string MTrigger { get; set; }
        public int Index { get; set; }
        public string DescripcionMenu { get; set; }
        public short SeleccionMultiple { get; set; }
        public short SeleccionItem { get; set; }
        public DateTime Modified { get; set; }
        public short CapturaCantidad { get; set; }
    }
}
