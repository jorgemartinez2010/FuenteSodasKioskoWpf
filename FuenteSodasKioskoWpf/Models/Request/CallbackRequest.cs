using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FuenteSodasKioskoWpf.Models.Request
{
    [XmlRoot("Callback")]
    public class CallbackRequest
    {
        [XmlElement("CallbackRequest")]  // ← agregar esto
        public CallbackRequestBody CallbackReq { get; set; } = null!;
    }

    public class CallbackRequestBody
    {
        public int ID { get; set; }
        public string RequestType { get; set; } = string.Empty;
        public string Prompt { get; set; } = string.Empty;
        public string PromptKey { get; set; } = string.Empty;
        public bool CanCancel { get; set; }
        public int DataLength { get; set; }
        [XmlElement("DataFieldList")]
        public DataFieldList DataFieldList { get; set; } = null!;
    }

    public class DataFieldList
    {
        [XmlElement("DataField")]
        public List<DataField> DataFields { get; set; } = new();
    }

    public class DataField
    {
        public int FieldID { get; set; }
        public string DataType { get; set; } = string.Empty;   // ONSCREENMESSAGE | NUMERIC | CHOICE
        public string Label { get; set; } = string.Empty;
        [XmlElement("UserSelection")]
        public List<UserSelection> UserSelections { get; set; } = new();
    }

    public class UserSelection
    {
        [XmlAttribute("DefaultSelection")]
        public bool DefaultSelection { get; set; }
        public string SelectionDescription { get; set; } = string.Empty;
        public string SelectionKey { get; set; } = string.Empty;
    }
}
