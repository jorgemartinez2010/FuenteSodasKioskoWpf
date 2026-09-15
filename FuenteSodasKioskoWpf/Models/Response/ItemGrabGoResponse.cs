using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FuenteSodasKioskoWpf.Models.Response
{
    [XmlRoot("AddItemGrabGoResponse")]
    public class AddItemGrabGoResponse
    {
        [XmlElement("AddItemResult")]
        public AddItemResult AddItemResult { get; set; } = new();
    }

    public class AddItemResult
    {
        public string ResponseCode { get; set; } = string.Empty;
        public string UPC { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        [XmlElement("TransactionTotals")]
        public TransactionTotals TransactionTotals { get; set; } = new();
    }

}
