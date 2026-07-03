using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows;
using Newtonsoft.Json;
using System.Security.Policy;
using System.Diagnostics.SymbolStore;

namespace ClearSitef
{
    public class ParametrosReporteCredicard
    {
        public int continuityFlag { get; set; }
        public string transferBuffer { get; set; }
        public string opmenu { get; set; }
        public string doc { get; set; }
    }
    public class ParametrosReportePlatco
    {
        public int continuityFlag { get; set; }
        public string transferBuffer { get; set; }
        public string opmenu { get; set; }
        public string doc { get; set; }
    }
    public class ParametrosCierreCredicard
    {
        public int continuityFlag { get; set; }
        public string transferBuffer { get; set; }
        public string opmenu { get; set; }
        public string doc { get; set; }
    }
    public class ParametrosCierrePlatco
    {
        public int continuityFlag { get; set; }
        public string transferBuffer { get; set; }
        public string opmenu { get; set; }
        public string doc { get; set; }
    }
    public class ParametrosAnulacion
    {
        public int continuityFlag { get; set; }
        public string transferBuffer { get; set; }
        public string opmenu { get; set; }
        public string doc { get; set; }
        public string tarjeta { get; set; }
        public string monto { get; set; }
    }
    public class LaRespuesta
    {
        public string Ticket { get; set; }
        public string resultado { get; set; }
        public string descripcion { get; set; }
    }
    public class cMenuSitef
    {

        public async Task<string> MenuSitefAsync(string elURL, string elParametro, string laOpcion) 
        {
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elURL);
            request.Content = new StringContent("{\n            \"continuityFlag\": 0,\n\t\t\t\"transferBuffer\": \"\",\n            \"opmenu\":\"2\",\n            \"doc\":\"NORMAL\"\n   }");
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            //MessageBox.Show(responseBody);
            LaRespuesta respuesta = JsonConvert.DeserializeObject<LaRespuesta>(responseBody);
            if (respuesta.Ticket == "")
            {
                MessageBox.Show(respuesta.descripcion);
                return respuesta.descripcion;
            }
            else
            {
                return respuesta.Ticket;
            }
            

        }
        public async Task<string> MenuSitefAnular(string elUrl, string elParametro, string laOpcion, string elComprobante, string tipoTarjeta, string elMonto)
        {

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elUrl);
                var ParametrosAnulacion = new ParametrosAnulacion
                {
                    continuityFlag = 0,
                    transferBuffer = "",
                    opmenu  = elParametro,
                    doc = elComprobante,
                    tarjeta = tipoTarjeta,
                    monto = elMonto
                };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosAnulacion);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            //MessageBox.Show(responseBody);
            LaRespuesta respuesta = JsonConvert.DeserializeObject<LaRespuesta>(responseBody);
            if (respuesta.Ticket == "")
            {
                MessageBox.Show(respuesta.descripcion);
                return respuesta.descripcion;
            }
            else
            {
                return respuesta.Ticket;
            }
        }
        public async Task<string> MenuSitefCierrePlatco(string elUrl, string elParametro, string laOpcion)
        {

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elUrl);
            var ParametrosCierrePlatco = new ParametrosCierrePlatco
            {
                continuityFlag = 0,
                transferBuffer = "",
                opmenu = elParametro,
                doc = laOpcion,
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosCierrePlatco);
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
        public async Task<string> MenuSitefCierreCredicard(string elUrl, string elParametro, string laOpcion)
        {

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elUrl);
            var ParametrosCierreCredicard = new ParametrosCierreCredicard
            {
                continuityFlag = 0,
                transferBuffer = "",
                opmenu = elParametro,
                doc = laOpcion,
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosCierreCredicard);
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
        public async Task<string> MenuSitefReportePlatco(string elUrl, string elParametro, string laOpcion)
        {

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elUrl);
            var ParametrosReportePlatco = new ParametrosReportePlatco
            {
                continuityFlag = 0,
                transferBuffer = "",
                opmenu = elParametro,
                doc = laOpcion,
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosReportePlatco);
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
        public async Task<string> MenuSitefReporteCredicard(string elUrl, string elParametro, string laOpcion)
        {

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elUrl);
            var ParametrosReporteCredicard = new ParametrosReporteCredicard
            {
                continuityFlag = 0,
                transferBuffer = "",
                opmenu = elParametro,
                doc = laOpcion,
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosReporteCredicard);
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
