using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ClearSitef
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class DataErrorVT
    {
        public string processing_date { get; set; }
        public MerchantIdentifyErrorVT merchant_identify { get; set; }
        public ErrorListVT error_list { get; set; }
    }

    public class ErrorListVT
    {
        public string error_code { get; set; }
        public string description { get; set; }
    }

    public class MerchantIdentifyErrorVT
    {
        public int integratorId { get; set; }
        public int merchantId { get; set; }
        public string terminalId { get; set; }
    }

    public class RespuestaErrorVT
    {
        public DataErrorVT data { get; set; }
    }


    public class DatosVerificacion
    {
        public string username { get; set; }
        public string token { get; set; }
        public int idbranch { get; set; }
        public string codestall { get; set; }
        public double amount { get; set; }
        public string paymenreference { get; set; }
        public string origendni { get; set; }
        public int receivingbank { get; set; }
        public int origenbank { get; set; }
        public string trxdate { get; set; }
    }

    public class DataVT
    {
        public MerchantIdentify merchant_identify { get; set; }
        public TransactionList transaction_list { get; set; }
        public string marcada { get; set; }
    }

    public class MerchantIdentifyVT
    {
        public int integratorId { get; set; }
        public int merchantId { get; set; }
        public string terminalId { get; set; }
    }

    public class RootVt
    {
        public DataVT data { get; set; }
    }

    public class TransactionListVT
    {
        public string trx_date { get; set; }
        public string trx_type { get; set; }
        public string authorization_code { get; set; }
        public int payment_reference { get; set; }
        public string payment_method { get; set; }
        public string destination_id { get; set; }
        public string currency { get; set; }
        public double amount { get; set; }
        public string destination_bank_id { get; set; }
    }



    public class cVerificarTransferencia
    {
        public async Task<string> VerificarTransfAPI(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, double elMonto, string laReferencia, string elID,int elBancoR, int elBancoE, string laFecha) 
        { 
            string mdToken = ClsClearSitef.MD5Hash(elToken);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(elURL),
                Headers = {
                    { "X-Version", "1" },
                    {HttpRequestHeader.ContentType.ToString(), "application/json" },
                    { HttpRequestHeader.Authorization.ToString(), elToken }
                }
            };
            var DatosVerificacion = new DatosVerificacion
            {
                username = elUsuario,
                token = mdToken,
                idbranch = elIdBranch,
                codestall = elCodeStall,
                amount = elMonto,
                paymenreference = laReferencia,
                origendni = elID,
                receivingbank = elBancoR,
                origenbank = elBancoE,
                trxdate = laFecha,
            };
            string JsonParametros = JsonConvert.SerializeObject(DatosVerificacion);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            string elMensaje = "";
            string nl = System.Environment.NewLine;
            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string ResponseBody = await response.Content.ReadAsStringAsync();
            if (ResponseBody == "{}") { return Convert.ToString("ERROR"); }
            if (ResponseBody.Contains("error_code") == true)
            {
                string ELJson = ResponseBody.Replace("[", "");
                ELJson = ELJson.Replace("]", "");
                RespuestaErrorVT respuesta = JsonConvert.DeserializeObject<RespuestaErrorVT>(ELJson);
                elMensaje = "Error: " + respuesta.data.error_list.description;

            }
            else
            {
                string ELJson = ResponseBody.Replace("[", "");
                ELJson = ELJson.Replace("]", "");
                RootVt respuesta = JsonConvert.DeserializeObject<RootVt>(ELJson);
                string elrecibo = "Fecha: " + respuesta.data.transaction_list.trx_date + nl;
                elrecibo += "Tipo Movimiento: " + respuesta.data.transaction_list.trx_type + nl;
                elrecibo += "Codigo Autorizacion: " + respuesta.data.transaction_list.authorization_code + nl;
                elrecibo += "Referencia: " + respuesta.data.transaction_list.payment_reference + nl;
                elrecibo += "Monto:" + respuesta.data.transaction_list.amount + nl;
                elrecibo += "Banco Destino: " + respuesta.data.transaction_list.destination_bank_id + nl;
 
                elMensaje = elrecibo;
            }
            return Convert.ToString(elMensaje);
        }

    }
}
