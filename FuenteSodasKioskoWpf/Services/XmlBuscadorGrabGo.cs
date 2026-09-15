using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace FuenteSodasKioskoWpf.Services
{
    public class XmlBuscadorGrabGo : IBuscadorProductoPorCodigo
    {
        private readonly IXMLService _xmlService;

        public XmlBuscadorGrabGo(IXMLService xmlService)
        {
            _xmlService = xmlService;
        }

        public async Task<AddItemGrabGoResponse?> BuscarAsync(string codigo)
        {
            try
            {
                var respuesta = await _xmlService.AddItemGrabGo(codigo);

                if (respuesta.AddItemResult.ResponseCode == "0")
                {
                    return respuesta;
                }
                return null;
            }
            catch (SocketException ex)
            {
                AppLog.Registrar("XmlGrabGo", ex);
                AppLog.MostrarEnPantalla(ex);
                return null;

            }
            catch (TimeoutException ex)
            {
                AppLog.Registrar("XmlGrabGo", ex);
                AppLog.MostrarEnPantalla(ex);
                return null;
            }
            catch (Exception ex)
            {
                // Errores de red/TCP/parseo — considera loggear y mostrar mensaje al usuario
                AppLog.Registrar("XmlGrabGo", ex);
                AppLog.MostrarEnPantalla(ex);
                return null;

            }
        }
    }
}
