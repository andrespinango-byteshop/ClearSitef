using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClearSitef
{
    public class ParametrosPagoMerchant
    {
        public int continuityFlag { get; set; }
        public string transferBuffer { get; set; }
        public int sitefFunction { get; set; }
        public double value { get; set; }
        public string saleInvoice { get; set; }
        public string invoiceDate { get; set; }
        public string invoiceTime { get; set; }
        public string tarjeta { get; set; }
        public string cedula { get; set; }
        public string tipo { get; set; }

    }
    public class cMerchant
    {
        public async Task<string> MerchantSitefPago(string elURL, double elMonto, string laFactura, string laFechaFact, string laHoraFact, string laTarjeta, string laCedula, string elTipoCuenta)
        {

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elURL);
            var ParametrosPagoMerchant = new ParametrosPagoMerchant
            {
                continuityFlag = 0,
                transferBuffer = "",
                sitefFunction = 0,
                value  = elMonto,
                saleInvoice = laFactura, //numero de factura
                invoiceDate = laFechaFact, // fecha
                invoiceTime = laHoraFact, //hora deseable colocar una hora estatica no influye en la transaccion.     
                tarjeta = laTarjeta, // #2 debito y #3credito 
                cedula = laCedula,
                tipo = elTipoCuenta // tipo: 1 corriente, 2 ahorro // 3 especial
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosPagoMerchant);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            //MessageBox.Show(responseBody);
            LaRespuesta respuesta = JsonConvert.DeserializeObject<LaRespuesta>(responseBody);
            if (respuesta.Ticket == "")
            {
                if (respuesta.resultado == null)
                {
                    MessageBox.Show(respuesta.descripcion);
                    return (respuesta.descripcion);
                }
                else
                {
                    MessageBox.Show(respuesta.resultado);
                    return respuesta.resultado;
                }
            }
            else
            {
                return respuesta.Ticket;
            }
        }
    }
}
