using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services
{
    public class MarcaProvider : IThemeProvider
    {
        private readonly ThemeConfig _config;
        public Marca Theme { get; private set; }

        public MarcaProvider(IOptions<ThemeConfig> options)
            => _config = options.Value;

        public Task InicializarAsync()
        {
            var tema = TemasDisponibles.Todos.FirstOrDefault(t => t.Nombre == _config.TemaNombre)
                       ?? TemasDisponibles.Rojo;

            Theme = new Marca
            {
                NombreNegocio = _config.NombreNegocio,
                TituloBienvenida = "¡Bienvenido!",
                SubtituloBienvenida = "Seleccione una opción para continuar",
                SloganPie = "¡Me encanta!",
                ColorPrimario = tema.ColorPrimario,
                ColorPrimarioOscuro = tema.ColorPrimarioOscuro,
                ColorAcento = tema.ColorAcento,
                ColorFondo = tema.ColorFondo,
                ColorTextoSobrePrimario = tema.ColorTextoSobrePrimario,
                SegundosInactividadReinicio = 0,
                Logo = _config.LogoPath
            };
            return Task.CompletedTask;
        }
    }
}