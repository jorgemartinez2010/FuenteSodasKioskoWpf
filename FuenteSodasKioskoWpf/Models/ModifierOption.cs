using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Models
{
    public class ModifierOption
    {
        public string Name { get; set; } = "";

        public decimal ExtraPrice { get; set; }

        public bool IsSelected { get; set; }

        public int Quantity { get; set; }
    }
}
