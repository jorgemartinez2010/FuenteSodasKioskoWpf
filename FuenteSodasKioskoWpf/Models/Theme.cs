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
        public string ColorMedio { get; set; }
        public string ColorLight { get; set; }
        public string ColorBotonRegresar { get; set; }
        public string ColorAcento { get; set; }
        public string ColorFondo { get; set; }
        public string ColorTextoSobrePrimario { get; set; }
        public string TerminalPagoPath { get; set; }
    }

    public static class TemasDisponibles
    {
        public static readonly Theme Verde = new()
        {
            Nombre = "Verde",
            ColorPrimario = "#14481c",
            ColorPrimarioOscuro = "#14481c",
            ColorMedio = "#2DA43F",
            ColorLight = "#EFF3EF",
            ColorBotonRegresar = "#356b40",
            ColorAcento = "#7CB342",
            ColorFondo = "#F4F6F4",
            ColorTextoSobrePrimario = "#FFFFFF",
            TerminalPagoPath = "FM_terminal_pago.png"
        };

        public static readonly Theme Rojo = new()
        {
            Nombre = "Rojo",
            ColorPrimario = "#C62828",
            ColorPrimarioOscuro = "#8E0000",
            ColorMedio = "#E37878",
            ColorLight = "#F3C4C4",
            ColorBotonRegresar = "#E37878",
            ColorAcento = "#EF5350",
            ColorFondo = "#FAF4F4",
            ColorTextoSobrePrimario = "#FFFFFF",
            TerminalPagoPath = "CL_terminal_pago.png"
        };

        public static IReadOnlyList<Theme> Todos { get; } = new[] { Verde, Rojo };
    }
}
