using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface ITicketPrinterService
    {
        void ImprimirTicketUsuario(TicketInfo ticket);
        void ImprimirTicketCocina(TicketInfo ticket);
    }

    public class TicketInfo
    {
        public string MetodoPago { get; set; }
        public decimal Total { get; set; }
        public DateTime Fecha { get; set; }
        public List<TicketItem> Items { get; set; } = new();
    }

    public class TicketItem
    {
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public string Notas { get; set; } // variantes, modificadores, etc.
    }
}
