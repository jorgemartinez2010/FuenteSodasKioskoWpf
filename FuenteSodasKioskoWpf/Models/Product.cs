using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.Models
{
    public class Product
    {
        public string upc { get; set; }
        public string BDescripcion { get; set; }
        public decimal normal_price { get; set; }
        public decimal special { get; set; }
        public double Special2 { get; set; }
        public int ROWNUMBER { get; set; }
        public string Description => BDescripcion;
    }
}
