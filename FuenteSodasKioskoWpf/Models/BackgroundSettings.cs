using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Models
{
    public class BackgroundSettings
    {
        public string ImagesFolder { get; set; } = "Images";
        public string StretchMode { get; set; } = "UniformToFill";
        public Dictionary<string, string> Windows { get; set; } = new();
        public Dictionary<string, string> Backgrounds { get; set; } = new();
    }
}
