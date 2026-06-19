using FuenteSodasKioskoWpf.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Models
{
    public class ModifierGroup
    {
        public int Index { get; set; }

        public string Name { get; set; } = "";

        public ModifierType Type { get; set; }
        public bool MultipleSelection { get; set; }

        public bool SingleSelection { get; set; }

        public bool CaptureQuantity { get; set; }

        public ObservableCollection<ModifierOption> Options { get; }
            = new();
        public bool Required { get; set; }
    }
}
