using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FuenteSodasKioskoWpf.Models.Response
{
    [XmlRoot("CallbackResponse")]
    public class CallbackResponse
    {

        public CallbackResult CallbackRes { get; set; } = null!;
    }

    public class CallbackResult
    {
        public int ID { get; set; }
        public string RequestType { get; set; } = "GENERICCALLBACK";
        public CallbackData CallbackData { get; set; } = null!;
    }

    public class CallbackData
    {
        public int FieldID { get; set; }
        public string FieldData { get; set; } = string.Empty;
        public bool Secure { get; set; }
    }

}
