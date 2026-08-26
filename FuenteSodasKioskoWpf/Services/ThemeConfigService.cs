using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services
{
    public class ThemeConfigService : IThemeConfigService
    {
        public string CarpetaBase { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "FuenteSodasKiosko");

        private string RutaConfig => Path.Combine(CarpetaBase, "config.json");

        public bool ExisteConfiguracion() => File.Exists(RutaConfig);

        public async Task<ThemeConfig> CargarAsync()
        {
            var json = await File.ReadAllTextAsync(RutaConfig);
            return JsonSerializer.Deserialize<ThemeConfig>(json);
        }

        public async Task GuardarAsync(ThemeConfig config)
        {
            Directory.CreateDirectory(CarpetaBase);
            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(RutaConfig, json);
        }
    }
}
