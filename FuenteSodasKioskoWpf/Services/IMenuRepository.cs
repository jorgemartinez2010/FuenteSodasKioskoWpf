using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Utilities;

namespace FuenteSodasKioskoWpf.Services;

/// <summary>
/// Contrato de acceso a datos del menú. La UI depende SOLO de esta interfaz,
/// de modo que migrar de JSON local a SQL Server / API no afecta la UI.
///
///   ObtenerCategoriasAsync     -> SP_OBTEN_MENUFUENTESODAS 2,...
///   ObtenerSubcategoriasAsync  -> SP_OBTEN_MENUFUENTESODAS 5,...,'EB'
///   ObtenerProductosAsync      -> SP_OBTEN_MENUFUENTESODAS 1,...,'B1'
///   ObtenerGruposAsync         -> tblPOSMenuFuenteSodasCab  where MTrigger='B1'
///   ObtenerOpcionesAsync       -> tblPOSMenuFuenteSodasdet  where MTrigger='B1'
/// </summary>
public interface IMenuRepository
{
    Task<Marca> ObtenerMarcaAsync();
    Task<IReadOnlyList<Categoria>> ObtenerCategoriasAsync();
    Task<IReadOnlyList<Subcategoria>> ObtenerSubcategoriasAsync(string categoriaTransKey);
    Task<IReadOnlyList<Producto>> ObtenerProductosAsync(string subcategoriaTrigger);
    Task<IReadOnlyList<GrupoPersonalizacion>> ObtenerGruposAsync(string trigger);
    Task<IReadOnlyList<OpcionPersonalizacion>> ObtenerOpcionesAsync(string trigger);
    Task<Result<ObservableCollection<POSCodeMenuButton>>> GetCategoriesAndSubCategories(int Tipo, string MTrigger);
    Task<Result<ObservableCollection<Product>>> GetProducts(int Tipo, string MTrigger, CancellationToken cancellationToken = default);
    Task<Result<MenuModifiersResponse>> GetMenuModifiers(string MTrigger);
}
