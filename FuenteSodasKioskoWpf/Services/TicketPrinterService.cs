using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FuenteSodasKioskoWpf.Interfaces;

namespace FuenteSodasKioskoWpf.Services
{
    /// <summary>
    /// Implementación temporal. Reemplaza con la impresora real
    /// sin cambiar nada en los ViewModels.
    /// </summary>
    public class TicketPrinterStub : ITicketPrinterService
    {
        public void ImprimirTicketUsuario(TicketInfo ticket)
        {
            // TODO: conectar con impresora térmica / PDF / email
            Debug.WriteLine("=== TICKET USUARIO ===");
            Debug.WriteLine($"Fecha:   {ticket.Fecha:dd/MM/yyyy HH:mm}");
            Debug.WriteLine($"Pago:    {ticket.MetodoPago}");
            foreach (var item in ticket.Items)
                Debug.WriteLine($"  {item.Cantidad}x {item.Nombre}  {item.Precio:C2}");
            Debug.WriteLine($"TOTAL:   {ticket.Total:C2}");
        }

        public void ImprimirTicketCocina(TicketInfo ticket)
        {
            // TODO: imprimir en la impresora de cocina
            Debug.WriteLine("=== TICKET COCINA ===");
            Debug.WriteLine($"Hora: {ticket.Fecha:HH:mm}");
            foreach (var item in ticket.Items)
            {
                Debug.WriteLine($"  [{item.Cantidad}] {item.Nombre}");
                if (!string.IsNullOrWhiteSpace(item.Notas))
                    Debug.WriteLine($"      >> {item.Notas}");
            }
        }
    }
}
