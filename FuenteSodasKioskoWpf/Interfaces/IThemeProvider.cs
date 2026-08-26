using FuenteSodasKioskoWpf.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Interfaces
{
    public interface IThemeProvider
    {
        Marca Theme { get; }
        Task InicializarAsync();
    }
}
