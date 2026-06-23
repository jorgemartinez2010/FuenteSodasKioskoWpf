using FuenteSodasKioskoWpf.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FuenteSodasKioskoWpf.Services
{
    public class XMLService : IXMLService
    {
        public XMLService()
        {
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
    }

}
