using System.Text.Json.Serialization;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf.Models;

/// <summary>Categoría principal. Origen: SP_OBTEN_MENUFUENTESODAS 2,... (BDescripcion / BTransKey).</summary>
public class Categoria
{
    [JsonPropertyName("transKey")] public string TransKey { get; set; } = string.Empty;
    [JsonPropertyName("descripcion")] public string Descripcion { get; set; } = string.Empty;
}

/// <summary>Subcategoría. Origen: SP_OBTEN_MENUFUENTESODAS 5,...,'EB'.
/// Su TransKey es también el "MTrigger" que dispara productos y personalización.</summary>
public class Subcategoria
{
    [JsonPropertyName("transKey")] public string TransKey { get; set; } = string.Empty;
    [JsonPropertyName("descripcion")] public string Descripcion { get; set; } = string.Empty;
}

/// <summary>Producto. Origen: SP_OBTEN_MENUFUENTESODAS 1,...,'B1'.
/// Se muestra <see cref="NormalPrice"/> como precio.</summary>
public class Producto
{
    [JsonPropertyName("upc")] public string Upc { get; set; } = string.Empty;
    [JsonPropertyName("description")] public string Description { get; set; } = string.Empty;
    [JsonPropertyName("normalPrice")] public decimal NormalPrice { get; set; }
    [JsonPropertyName("special")] public decimal Special { get; set; }
    [JsonPropertyName("special2")] public decimal Special2 { get; set; }
    [JsonPropertyName("rowNumber")] public int RowNumber { get; set; }

    [JsonIgnore] public string Trigger { get; set; } = string.Empty;
    [JsonIgnore] public decimal PrecioMostrar => NormalPrice;
}

/// <summary>Encabezado de grupo de personalización. Origen: tblPOSMenuFuenteSodasCab.</summary>
public class GrupoPersonalizacion
{
    [JsonPropertyName("index")] public int Index { get; set; }
    [JsonPropertyName("descripcionMenu")] public string DescripcionMenu { get; set; } = string.Empty;
    [JsonPropertyName("seleccionMultiple")] public bool SeleccionMultiple { get; set; }
    [JsonPropertyName("seleccionItem")] public bool SeleccionItem { get; set; }
    [JsonPropertyName("capturaCantidad")] public bool CapturaCantidad { get; set; }
    [JsonPropertyName("maxOpciones")] public int MaxOpciones { get; set; } = 8;
}

/// <summary>Opción de un grupo de personalización. Origen: tblPOSMenuFuenteSodasdet.</summary>
public class OpcionPersonalizacion
{
    [JsonPropertyName("bIndex")] public int BIndex { get; set; }
    [JsonPropertyName("menuCab")] public int MenuCab { get; set; }
    [JsonPropertyName("descripcion")] public string Descripcion { get; set; } = string.Empty;
    [JsonPropertyName("upcCosto")] public string UpcCosto { get; set; } = string.Empty;
    [JsonPropertyName("precioExtra")] public decimal PrecioExtra { get; set; }
    [JsonPropertyName("bTransKey")] public string BTransKey { get; set; } = string.Empty;

}

/// <summary>Configuración de marca (parametrizable). Origen: marca.json.</summary>
public class Marca
{
    [JsonPropertyName("nombreNegocio")] public string NombreNegocio { get; set; } = string.Empty;
    [JsonPropertyName("tituloBienvenida")] public string TituloBienvenida { get; set; } = "¡Bienvenido!";
    [JsonPropertyName("subtituloBienvenida")] public string SubtituloBienvenida { get; set; } = string.Empty;
    [JsonPropertyName("esloganPie")] public string EsloganPie { get; set; } = string.Empty;
    [JsonPropertyName("colorPrimario")] public string ColorPrimario { get; set; } = "#2E7D32";
    [JsonPropertyName("colorPrimarioOscuro")] public string ColorPrimarioOscuro { get; set; } = "#1B5E20";
    [JsonPropertyName("colorMedio")] public string ColorMedio { get; set; } = "#1B5E20";
    [JsonPropertyName("colorLight")] public string ColorLight { get; set; } = "#1B5E20";
    [JsonPropertyName("colorBotonRegresar")] public string ColorBotonRegresar { get; set; } = "#1B5E20";
    [JsonPropertyName("colorAcento")] public string ColorAcento { get; set; } = "#7CB342";
    [JsonPropertyName("colorFondo")] public string ColorFondo { get; set; } = "#F4F6F4";
    [JsonPropertyName("colorTextoSobrePrimario")] public string ColorTextoSobrePrimario { get; set; } = "#FFFFFF";
    [JsonPropertyName("segundosInactividadReinicio")] public int SegundosInactividadReinicio { get; set; }
    [JsonPropertyName("logo")] public string Logo { get; set; }
    [JsonPropertyName("nombreNegocioExtendido")] public string NombreNegocioExtendido { get; set; }
    [JsonPropertyName("terminalPago")] public string TerminalPago { get; set; }
}
