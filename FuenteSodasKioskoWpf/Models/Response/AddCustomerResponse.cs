using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FuenteSodasKioskoWpf.Models.Response
{
    [XmlRoot("AddCustomerResponse")]
    public class AddCustomerResponse
    {
        public AddCustomerResult AddCustomerResult { get; set; } = null!;
    }

    public class AddCustomerResult
    {
        public int RequestID { get; set; }
        public int ResponseCode { get; set; }
        public CustomerInfo CustomerInfo { get; set; } = null!;
    }

    public class CustomerInfo
    {
        public string CustomerID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int YTDPoints { get; set; }
    }
}
