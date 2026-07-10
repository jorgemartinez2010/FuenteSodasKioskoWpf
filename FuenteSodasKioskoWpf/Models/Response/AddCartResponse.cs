using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FuenteSodasKioskoWpf.Models.Response
{

    [XmlRoot("AddCartResponse")]
    public class AddCartResponse
    {
        public AddCartResult AddCartResult { get; set; } = null!;
    }

    public class AddCartResult
    {
        public string? RequestID { get; set; }
        public int ResponseCode { get; set; }
        public TransactionTotals TransactionTotals { get; set; } = null!;
    }

    public class TransactionTotals
    {
        public decimal Total { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Tax { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalSavings { get; set; }
    }
}
