using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Models
{
    public class Theme
    {
        public string Nombre { get; set; }
        public string ColorPrimario { get; set; }
        public string ColorPrimarioOscuro { get; set; }
        public string ColorAcento { get; set; }
        public string ColorFondo { get; set; }
        public string ColorTextoSobrePrimario { get; set; }
    }

    public static class TemasDisponibles
    {
        public static readonly Theme Verde = new()
        {
            Nombre = "Verde",
            ColorPrimario = "#2E7D32",
            ColorPrimarioOscuro = "#1B5E20",
            ColorAcento = "#7CB342",
            ColorFondo = "#F4F6F4",
            ColorTextoSobrePrimario = "#FFFFFF"
        };

        public static readonly Theme Rojo = new()
        {
            Nombre = "Rojo",
            ColorPrimario = "#C62828",
            ColorPrimarioOscuro = "#8E0000",
            ColorAcento = "#EF5350",
            ColorFondo = "#FAF4F4",
            ColorTextoSobrePrimario = "#FFFFFF"
        };

        public static IReadOnlyList<Theme> Todos { get; } = new[] { Verde, Rojo };
    }
}
