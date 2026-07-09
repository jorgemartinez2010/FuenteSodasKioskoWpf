using Azure.Core;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Models.Request;
using FuenteSodasKioskoWpf.Models.Response;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace FuenteSodasKioskoWpf.Services
{
    public class XMLService : IXMLService
    {
        private static readonly string Ip = Environment.GetEnvironmentVariable("IPXmlFuenteSodas") ?? "No se obtuvo IP";
        private static readonly string Puerto = Environment.GetEnvironmentVariable("PUERTOXmlFuenteSodas") ?? "No se obtuvo Puerto";
        public XMLService()
        {
            XmlLogger.Log("INFO", new XDocument(
                new XElement("Conexion",
                    new XElement("IP", Ip),
                    new XElement("Puerto", Puerto)
                )
            ));
        }
        private static async Task<XDocument> EnviarXml(XDocument xmlEnvio)
        {
            XmlLogger.Log("ENVIO", xmlEnvio); // log de lo que se envía

            byte[] datos = Encoding.UTF8.GetBytes(xmlEnvio.ToString());

            using TcpClient client = new();

            await client.ConnectAsync(Ip, int.Parse(Puerto));
            using NetworkStream stream = client.GetStream();

            // Enviar
            await stream.WriteAsync(datos, 0, datos.Length);

            // Recibir respuesta
            byte[] buffer = new byte[4096];
            int bytesRead = await stream.ReadAsync(buffer);
            string respuesta = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            XmlLogger.Log("RESPUESTA", XDocument.Parse(respuesta)); // log de lo que se recibe

            return XDocument.Parse(respuesta);
        }
        private static async Task SendXml(NetworkStream stream, XDocument xml)
        {
            byte[] data = Encoding.UTF8.GetBytes(xml.ToString());
            await stream.WriteAsync(data, 0, data.Length);
        }

        private static async Task<XDocument> ReceiveXml(NetworkStream stream)
        {
            byte[] buffer = new byte[8192];
            int bytes = await stream.ReadAsync(buffer);

            string xml = Encoding.UTF8.GetString(buffer, 0, bytes);

            return XDocument.Parse(xml);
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
                    var xmlRespuesta = XDocument.Parse(texto);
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
        public async Task<string> EnviarPagoAsync()
        {
            var xml = new XDocument();
            try
            {
                xml = new XDocument(
                        new XElement("Message",
                        new XElement("From", "Cliente"),
                        new XElement("Text", "Hola servidor"),
                        new XElement("Timestamp", DateTime.Now)
                )
                );
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
            }
            byte[] datos = Encoding.UTF8.GetBytes(xml.ToString());

            using TcpClient client = new();
            await client.ConnectAsync("127.0.0.1", 5000);

            using NetworkStream stream = client.GetStream();
            await stream.WriteAsync(datos, 0, datos.Length);

            //Respuesta:
            byte[] buffer = new byte[4096];

            int bytesRead = await stream.ReadAsync(buffer);

            string respuesta =
            Encoding.UTF8.GetString(buffer, 0, bytesRead);

            var doc = XDocument.Parse(respuesta);
            return respuesta;
        }
        public async Task<(int RequestID, int ResponseCode)> LoginPOS()
        {
            var xml = new XDocument();

            try
            {
                xml = new XDocument(
                        new XElement("Initialize",
                            new XElement("InitializeRequest",
                                new XElement("OperatorID", "99999999"),
                                new XElement("TerminalNumber", "99"),
                                new XElement("Recovery", false)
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
        public async Task<(int RequestID, int ResponseCode)> SignOffPOS()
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

            int requestId = (int)respuesta.Descendants("RequestID").First();
            int responseCode = (int)respuesta.Descendants("ResponseCode").First();

            return (requestId, responseCode);
        }
        public async Task<AddCartResponse> AddCart(IEnumerable<LineaPedido> lineas)
        {
            var xml = new XDocument();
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
                Debug.WriteLine(e.Message);
            }

            var respuesta = await EnviarXml(xml);

            var serializer = new XmlSerializer(typeof(AddCartResponse));

            using var reader = new StringReader(respuesta.ToString());

            var data = (AddCartResponse)serializer.Deserialize(reader)!;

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

            var respuesta = await EnviarXml(xml);

            int requestId = (int)respuesta.Descendants("RequestID").First();
            int responseCode = (int)respuesta.Descendants("ResponseCode").First();

            return (requestId, responseCode);
        }
        public async Task<(int RequestID, int ResponseCode)> PayCardLey()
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
                            new XElement("TCLEYIdentifier",
                                new XElement("Amount", "5.60"),
                                new XElement("Description", "TCLEY"),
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
        public async Task<(int RequestID, int ResponseCode)> CardEmployee(string NumberEmployee)
        {
            var xml = new XDocument();

            try
            {
                xml = new XDocument(
                    new XElement("AddCustomer",
                        new XElement("AddCustomerRequest",
                            new XElement("ParameterExtension", ""),
                            new XElement("RequestID", "107"),
                            new XElement("TipoDescuento", "E"),
                            new XElement("CustomerIdentifier",
                                new XElement("CustomerID", NumberEmployee),
                                new XElement("Type", ""),
                                new XElement("ExpirationDate",
                                    new XElement("Date", "")
                                )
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
            Debug.WriteLine(respuesta);
            int requestId = (int)respuesta.Descendants("RequestID").First();
            int responseCode = (int)respuesta.Descendants("ResponseCode").First();

            return (requestId, responseCode);
        }
    }
}
