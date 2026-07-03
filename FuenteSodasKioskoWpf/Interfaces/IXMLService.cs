using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface IXMLService
    {
        Task<string> EnviarPagoAsync();
        Task<(int RequestID, int ResponseCode)> LoginPOS();
        Task<(int RequestID, int ResponseCode)> SignOffPOS();
        Task<AddCartResponse> AddCart(IEnumerable<LineaPedido> lineas);
        Task<(decimal Total, int ResponseCode)> GetTotal();
        Task<(int RequestID, int ResponseCode)> PayCash(decimal Amount);
        Task<(int RequestID, int ResponseCode)> PayCard(string Identifier, decimal Amount, string Description);
        Task<(int RequestID, int ResponseCode)> PayCardLey();
        Task<(int RequestID, int ResponseCode)> CardEmployee(string NumberEmployee);
        Task<AddCustomerResponse> AddCustomer(string numeroEmpleado, ICallbackHandler handler);
    }
}
