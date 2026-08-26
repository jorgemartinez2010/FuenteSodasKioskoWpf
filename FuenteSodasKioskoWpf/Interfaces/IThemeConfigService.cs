using FuenteSodasKioskoWpf.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface IThemeConfigService
    {
        string CarpetaBase { get; }
        bool ExisteConfiguracion();
        Task<ThemeConfig> CargarAsync();
        Task GuardarAsync(ThemeConfig config);
    }
}
