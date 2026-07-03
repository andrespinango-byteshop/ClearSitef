using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Web.Script.Serialization;
using System.Windows;
using Newtonsoft.Json.Linq;
using RestSharp;
namespace ClearSitef
{
    public class ParametrosReporte
    {
        public string username { get; set; }
        public string token { get; set; }
        public string code { get; set; }
        public int idBranch { get; set; }
        public string trxDateIni { get; set; }
        public string trxDateEnd { get; set; }
        public string typeReport { get; set; }
        public int adquiriente { get; set; }

    }
    public class cReporteSitef
    {
        public async Task<string> ReportePM(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string FechaIni, string FechaFin, string TipoReporte, int ElBancoA)
        {
            string MdToken = ClsClearSitef.MD5Hash(elToken);
            string nl = System.Environment.NewLine;
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(elURL),
                Headers =
                {
                    { "X-Version", "1" },
                    {HttpRequestHeader.ContentType.ToString(), "application/json" },
                    { HttpRequestHeader.Authorization.ToString(), elToken }

                }
            };
            var ParametrosReporte = new ParametrosReporte
            {
                username = elUsuario,
                token = MdToken,
                code = elCodeStall,
                idBranch = elIdBranch,
                trxDateIni = FechaIni,
                trxDateEnd = FechaFin,
                typeReport = TipoReporte,
                adquiriente = ElBancoA
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosReporte);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            JObject elReporte = JObject.Parse(responseBody);
            var losTotales = JObject.Parse(responseBody);
            string losTotalesTexto = Convert.ToString(losTotales["data"]["Totales"]);
            losTotalesTexto = losTotalesTexto.Replace("{", "");
            losTotalesTexto = losTotalesTexto.Replace("}", "");
            losTotalesTexto = losTotalesTexto.Replace(",", "");
            losTotalesTexto = losTotalesTexto.Replace("_", " ");
            losTotalesTexto = losTotalesTexto.Replace("\"", " ");
           // MessageBox.Show(losTotalesTexto);
            //foreach (var a in elReporte.DescendantsAndSelf())
            //{
            //    if (a is JObject obj)
            //        foreach (var prop in obj.Properties())
            //            if (!(prop.Value is JObject) && !(prop.Value is JArray))
            //                 MessageBox.Show("  {0}: {1}" + "n: "+ prop.Name + "v:" + prop.Value);
            //}

            //JObject losTotales = new JObject(new JProperty("Totales", elReporte));
            string laSucursal = (string)elReporte["data"]["Sucursal"];
            //string losTotales = (string)elReporte["data"][0]["Total_Transaciones"];
            JArray elHistorico = (JArray)elReporte["data"]["Historico"];
            //JArray losTotales = (JArray)elReporte["data"]["Totales"];
            IList<string> losDetalles = elHistorico.Select(el => el.ToString()).ToList();
            int elPad = 0; 
            if(TipoReporte == "totales")
            {
                elPad = 10;
            }
            else
            {
                elPad = 125;
            }
            string elMensaje = " ";
            elMensaje += "Sucursal: " + laSucursal + nl;
            elMensaje += "Lote " + "Id ".PadRight(6) + "  Nombre Transaccion " + "Monto".PadRight(12) + " Id Destino " + " Id Merchant " + " Nro. Factura " + " Referencia Pago ";
            elMensaje += "Fecha Transaccion " + " Mensaje".PadLeft(elPad) + "  Numero Destino " + "Banco Destino " + "Adquiriente " + "Codigo "  + nl;
            //MessageBox.Show(Convert.ToString(losDetalles.Count));
            for(int i=0; i < losDetalles.Count; i++)
            {
                elMensaje += Convert.ToString(elHistorico[i]["lote"]).PadLeft(4) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["id"]).PadLeft(6) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["nameTransaction"]).PadLeft(19) + " ";
                string M = string.Format("{0:N}", elHistorico[i]["amount"]); 
                elMensaje += Convert.ToString(M).PadLeft(12) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["destinationId"]).PadLeft(10) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["merchantId"]).PadLeft(12) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["invoiceNumber"]).PadLeft(13) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["paymentReference"]).PadLeft(16) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["dateTransaction"]).PadLeft(20) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["transMsg"]).PadLeft(elPad) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["destinationMobile"]).PadLeft(13) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["destinationBank"]).PadLeft(12) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["adquiriente"]).PadLeft(12) + " ";
                elMensaje += Convert.ToString(elHistorico[i]["transCode"]).PadLeft(6) + nl;
            }
            elMensaje += losTotalesTexto;
               // MessageBox.Show(elMensaje);
        
            
            return elMensaje;
        }
    }
}
