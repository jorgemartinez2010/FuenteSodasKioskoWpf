using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.Models
{
    public class POSCodeMenuButton
    {
        public string MTrigger { get; set; }
        public int BIndex { get; set; }
        public string BDescripcion { get; set; } 
        public string BTransKey { get; set; }
        public int BIncReturn { get; set; }
        public DateTime Modified { get; set; }
        public string Description => BDescripcion;
        public int FontSizeDescripcion => Description.Length > 25 ? 22 : 26;
    }
}
