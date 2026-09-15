using Azure.Core;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Models.Request;
using FuenteSodasKioskoWpf.Models.Response;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace FuenteSodasKioskoWpf.Services
{
    public class XMLService : IXMLService
    {
        private static readonly string Ip = Environment.GetEnvironmentVariable("IPXmlFuenteSodas") ?? "No se obtuvo IP";
        private static readonly string Puerto = Environment.GetEnvironmentVariable("PUERTOXmlFuenteSodas") ?? "No se obtuvo Puerto";
        private readonly PosSettings _posSettings;
        public XMLService(IOptions<PosSettings> options)
        {
            _posSettings = options.Value;
            XmlLogger.Log("INFO", new XDocument(
                new XElement("Conexion",
                    new XElement("IP", Ip),
                    new XElement("Puerto", Puerto)
                )
            ));
        }
        private static async Task<XDocument> EnviarXml(XDocument xmlEnvio, int timeoutSegundos = 120)
        {
            XmlLogger.Log("XML_ENVIO", xmlEnvio);
            byte[] datos = Encoding.UTF8.GetBytes(xmlEnvio.ToString());
            using TcpClient client = new();
            using CancellationTokenSource cts = new(TimeSpan.FromSeconds(timeoutSegundos));

            try
            {
                XmlLogger.Log("CONEXION_INTENTO", $"Intentando conectar a {Ip}:{Puerto}");
                await client.ConnectAsync(Ip, int.Parse(Puerto), cts.Token);
                XmlLogger.Log("CONEXION_ESTABLECIDA", $"Conexión establecida a {Ip}:{Puerto}");

                using NetworkStream stream = client.GetStream();
                await stream.WriteAsync(datos, cts.Token);

                XmlLogger.Log("XML_ENVIADO", xmlEnvio);


                using var memoria = new MemoryStream();
                byte[] buffer = new byte[4096];

                while (true)
                {
                    int bytesRead = await stream.ReadAsync(buffer, cts.Token);
                    if (bytesRead == 0)
                        break; // el servidor cerró la conexión

                    await memoria.WriteAsync(buffer, 0, bytesRead);

                    // Intento de parseo incremental: si ya tenemos el XML completo, esto funciona
                    try
                    {
                        memoria.Position = 0;
                        var doc = XDocument.Load(memoria);
                        var respuestaTexto = Encoding.UTF8.GetString(memoria.ToArray());
                        XmlLogger.Log("XML_RECIBIDO", respuestaTexto);
                        return doc;
                    }
                    catch (XmlException)
                    {
                        memoria.Position = memoria.Length; // seguimos acumulando, todavía incompleto
                    }
                }

                throw new IOException("La conexión se cerró antes de recibir un XML completo.");
            }
            catch (OperationCanceledException)
            {
                XmlLogger.Log("ERROR_TIMEOUT", $"Tiempo de espera agotado con {Ip}:{Puerto}");
                throw;
            }
            catch (SocketException ex)
            {
                XmlLogger.Log(
                    "ERROR_SOCKET",
                    $"No se pudo conectar a {Ip}:{Puerto}. " +
                    $"ErrorCode={ex.ErrorCode}, SocketErrorCode={ex.SocketErrorCode}, " +
                    $"Mensaje={ex.Message}");
                throw;
            }
        }
        public async Task<AddCustomerResponse> AddCustomer(string numeroEmpleado, ICallbackHandler handler)
        {
            var xml = new XDocument(
                new XElement("AddCustomer",
                    new XElement("AddCustomerRequest",
                        new XElement("ParameterExtension", ""),
                        new XElement("RequestID", "107"),
                        new XElement("TipoDescuento", "ED"),
                        new XElement("CustomerIdentifier",
                            new XElement("CustomerID", numeroEmpleado),
                            new XElement("Type", ""),
                            new XElement("ExpirationDate",
                                new XElement("Date", "")
                            )
                        )
                    )
                )
            );

            XmlLogger.Log("ENVIO", xml);
            byte[] datos = Encoding.UTF8.GetBytes(xml.ToString());

            using TcpClient client = new();
            await client.ConnectAsync(Ip, int.Parse(Puerto));
            using NetworkStream stream = client.GetStream();

            try
            {
                await stream.WriteAsync(datos, 0, datos.Length);

                byte[] buffer = new byte[4096];
                while (true)
                {
                    int bytesRead = await stream.ReadAsync(buffer);
                    string texto = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    XmlLogger.Log("RESPUESTA", texto);
                    var xmlRespuesta = new XDocument();

                    try
                    {
                        xmlRespuesta = XDocument.Parse(texto);
                        XmlLogger.Log("RESPUESTA PARSEADA", xmlRespuesta);
                    }
                    catch (Exception ex)
                    {
                        XmlLogger.Log("Error al parsear la respuesta XML en AddCustomer", ex.Message);
                    }

                    var rootName = xmlRespuesta.Root?.Name.LocalName;

                    if (rootName == "AddCustomerResponse")
                    {
                        var serializer = new XmlSerializer(typeof(AddCustomerResponse));
                        using var reader = new StringReader(texto);
                        return (AddCustomerResponse)serializer.Deserialize(reader)!;
                    }

                    if (rootName == "Callback")
                    {
                        var serializer = new XmlSerializer(typeof(CallbackRequest));
                        using var reader = new StringReader(texto);
                        var callbackRequest = (CallbackRequest)serializer.Deserialize(reader)!;

                        // Si el usuario cancela aquí, esto lanza OperationCanceledException
                        var fieldData = await handler.ManejarAsync(callbackRequest.CallbackReq);

                        var callbackResponse = new XDocument(
                                                new XElement("CallbackResponse",
                                                    new XElement("CallbackResult",
                                                        new XElement("ID", callbackRequest.CallbackReq.ID),
                                                        new XElement("RequestType", "GENERICCALLBACK"),
                                                        new XElement("CallbackData",
                                                            new XElement("FieldID", "0"),
                                                            new XElement("FieldData", fieldData),
                                                            new XElement("Secure", "false")
                                                        )
                                                    )
                                                )
                                            );
                        XmlLogger.Log("ENVIO", callbackResponse.ToString());
                        byte[] respBytes = Encoding.UTF8.GetBytes(callbackResponse.ToString());
                        await stream.WriteAsync(respBytes, 0, respBytes.Length);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // El usuario canceló: no hay AddCustomerResponse que devolver
                throw;
            }
            finally
            {
                handler.CerrarVentana();
            }
        }
        public async Task<(int RequestID, int ResponseCode)> LoginPOS()
        {

            var xml = new XDocument(
                     new XElement("Initialize",
                         new XElement("InitializeRequest",
                             new XElement("OperatorID", "99999999"),
                             new XElement("TerminalNumber", "99"),
                             new XElement("Recovery", false)
                         )
                     )
             );

            var respuesta = await EnviarXml(xml);

            int requestId = (int)respuesta.Descendants("RequestID").First();
            int responseCode = (int)respuesta.Descendants("ResponseCode").First();

            return (requestId, responseCode);
        }
        public async Task<int> SignOffPOS()
        {
            var xml = new XDocument();

            try
            {
                xml = new XDocument(
                        new XElement("SignOff",
                            new XElement("SignOffRequest",
                                new XElement("OperatorID", "99999999")
                            )
                        )
                );
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
            }

            var respuesta = await EnviarXml(xml);

            int responseCode = (int)respuesta.Descendants("ResponseCode").First();

            return responseCode;
        }
        public async Task<AddCartResponse> AddCart(IEnumerable<LineaPedido> lineas)
        {
            XDocument xml;
            try
            {
                xml = new XDocument(
                    new XElement("AddCart",
                        new XElement("AddCartTransactionRequest",
                            new XElement("plu",
                                lineas.Select(l =>
                                    new XElement("Plu",
                                        new XElement("upc", l.Upc),
                                        new XElement("cantidad", l.Cantidad.ToString("F1")),
                                        new XElement("precio", l.PrecioUnitario.ToString("F2")),
                                        new XElement("categoria", "")
                                    )
                                )
                            ),
                            new XElement("extras",
                                lineas.Where(l => l.TieneOpciones).SelectMany(l =>
                                    l.Opciones.Select(o =>
                                        new XElement("art",
                                            new XElement("upc", l.Upc),
                                            new XElement("DescripcionUPC", l.Descripcion),
                                            new XElement("Descripcionextra", o.OpcionDescripcion),
                                            new XElement("cantidad", o.Cantidad.ToString("F1")),
                                            new XElement("UPCLigado", "")
                                        )
                                    )
                                )
                            )
                        )
                    )
                );
            }
            catch (Exception e)
            {
                AppLog.Registrar("Error al construir el XML para AddCart", e);
                throw;
            }

            var respuesta = await EnviarXml(xml);

            AddCartResponse data;
            try
            {
                var serializer = new XmlSerializer(typeof(AddCartResponse));
                using var reader = new StringReader(respuesta.ToString());
                data = (AddCartResponse)serializer.Deserialize(reader)!;

            }
            catch (Exception e)
            {
                AppLog.Registrar("Error al deserializar la respuesta de AddCart", e);
                throw;
            }
            return data;
        }
        public async Task<(decimal Total, int ResponseCode)> GetTotal()
        {
            var xml = new XDocument();

            try
            {
                xml = new XDocument(
                        new XElement("GetTotals",
                            new XElement("GetTotalsRequest",
                                new XElement("ParameterExtension", ""),
                                new XElement("EnableCallback", true),
                                new XElement("RequestID", 108)
                            )
                        )
                );
            }
            catch (Exception e)
            {
                AppLog.Registrar("Error al construir el XML para GetTotal", e);
                Debug.WriteLine(e.Message);
            }

            var respuesta = await EnviarXml(xml);

            decimal total = (decimal)respuesta.Descendants("Total").First();
            int responseCode = (int)respuesta.Descendants("ResponseCode").First();

            return (total, responseCode);
        }
        public async Task<(int RequestID, int ResponseCode)> PayCash(decimal Amount)
        {
            var xml = new XDocument();

            try
            {
                xml = new XDocument(
                        new XElement("AddTender",
                            new XElement("AddTenderRequest",
                                new XElement("ParameterExtension", ""),
                                new XElement("OperatorID", ""),
                                new XElement("EnableCallback", true),
                                new XElement("RequestID", "124"),
                                new XElement("CashIdentifier",
                                    new XElement("Amount", Amount),
                                    new XElement("IsVoid", false)
                                )
                            )
                        )
                );
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
            }

            var respuesta = await EnviarXml(xml);

            int requestId = (int)respuesta.Descendants("RequestID").First();
            int responseCode = (int)respuesta.Descendants("ResponseCode").First();

            return (requestId, responseCode);
        }
        public async Task<(int RequestID, int ResponseCode)> PayCard(string Identifier, decimal Amount, string Description)
        {
            var xml = new XDocument();

            try
            {
                xml = new XDocument(
                        new XElement("AddTender",
                            new XElement("AddTenderRequest",
                                new XElement("ParameterExtension", ""),
                                new XElement("OperatorID", ""),
                                new XElement("EnableCallback", true),
                                new XElement("RequestID", "109"),
                                new XElement(Identifier,
                                    new XElement("Amount", Amount),
                                    new XElement("Description", Description),
                                    new XElement("IsVoid", false)
                                )
                            )
                        )
                );
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
            }

            var respuesta = await EnviarXml(xml, _posSettings.TimeoutPagoTarjetaSegundos);

            int requestId = (int)respuesta.Descendants("RequestID").First();
            int responseCode = (int)respuesta.Descendants("ResponseCode").First();

            return (requestId, responseCode);
        }
        public async Task<AddItemGrabGoResponse> AddItemGrabGo(string CodigoEscaneado)
        {
            XDocument xml;
            try
            {
                xml = new XDocument(
                    new XDeclaration("1.0", "UTF-8", null),
                    new XElement("AddItemGrabGo",
                        new XElement("AddItemTransactionRequest",
                            new XElement("plu",
                                new XElement("upc", CodigoEscaneado),
                                new XElement("cantidad", 1)
                            )
                        )
                    )
                );
            }
            catch (Exception e)
            {
                AppLog.Registrar("Error al construir el XML para GrabAndGo", e);
                throw;
            }

            var respuesta = await EnviarXml(xml);

            AddItemGrabGoResponse data;
            try
            {
                var serializer = new XmlSerializer(typeof(AddItemGrabGoResponse));
                using var reader = new StringReader(respuesta.ToString());
                data = (AddItemGrabGoResponse)serializer.Deserialize(reader)!;

            }
            catch (Exception e)
            {
                AppLog.Registrar("Error al deserializar la respuesta de GrabAndGo", e);
                throw;
            }
            return data;
        }

    }
}
