using System;

namespace FuenteSodasKioskoWpf.Services;

/// <summary>Excepción con mensaje claro cuando falla la carga de un archivo de datos.</summary>
public class DatosKioskoException : Exception
{
    public DatosKioskoException(string message, Exception? inner = null) : base(message, inner) { }
}
