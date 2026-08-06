using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.Interfaces.Images
{
    public interface IImageResolverService
    {
        Task<ImageSource?> ResolverAsync(string upc, bool esCaja = false, CancellationToken token = default);
        Task<ImageSource?> ResolverSubcategoriaAsync(string trigger, IEnumerable<string> upcs, CancellationToken token = default);
        void PrecargarEnBackground(IEnumerable<string> upcs, CancellationToken token);
    }
}
