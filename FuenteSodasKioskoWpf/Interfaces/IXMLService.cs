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
        Task<(int RequestID, int ResponseCode)> LoginPOS();
        Task<int> SignOffPOS();
        Task<AddCartResponse> AddCart(IEnumerable<LineaPedido> lineas);
        Task<(decimal Total, int ResponseCode)> GetTotal();
        Task<(int RequestID, int ResponseCode)> PayCash(decimal Amount);
        Task<(int RequestID, int ResponseCode)> PayCard(string Identifier, decimal Amount, string Description);
        Task<AddCustomerResponse> AddCustomer(string numeroEmpleado, ICallbackHandler handler);
        Task<AddItemGrabGoResponse> AddItemGrabGo(string CodigoEscaneado);
    }
}
