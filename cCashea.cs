using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Diagnostics.Eventing.Reader;

namespace ClearSitef
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ParametrosCashea3
    {
        public string username { get; set; }
        public string token { get; set; }
        public int idbranch { get; set; }
        public string codestall { get; set; }
        public string destinationid { get; set; }
        public string invoicenumber { get; set; }
        public double amount { get; set; }
        public string orden { get; set; }

    }
    public class c3Data
    {
        public c3MerchantIdentify merchant_identify { get; set; }
        public c3TransactionC2pResponse transaction_c2p_response { get; set; }
    }

    public class c3MerchantIdentify
    {
        public int integratorId { get; set; }
        public int merchantId { get; set; }
        public string terminalId { get; set; }
    }

    public class RespuestaCashea3
    {
        public c3Data data { get; set; }
    }

    public class c3TransactionC2pResponse
    {
        public string processing_date { get; set; }
        public string trx_status { get; set; }
        public string trx_internal_status { get; set; }
        public string trx_type { get; set; }
        public string authorization_code { get; set; }
        public string payment_method { get; set; }
        public string invoice_number { get; set; }
        public double service_fee { get; set; }
        public string currency { get; set; }
    }
    public class c2Data
    {
        public c2MerchantIdentify merchant_identify { get; set; }
        public c2TransactionC2pResponse transaction_c2p_response { get; set; }
    }

    public class c2MerchantIdentify
    {
        public int integratorId { get; set; }
        public int merchantId { get; set; }
        public string terminalId { get; set; }
    }

    public class RespuestaCashea2
    {
        public c2Data data { get; set; }
    }

    public class c2TransactionC2pResponse
    {
        public string processing_date { get; set; }
        public string trx_status { get; set; }
        public string trx_internal_status { get; set; }
        public string trx_type { get; set; }
        public string authorization_code { get; set; }
        public string payment_method { get; set; }
        public string invoice_number { get; set; }
        public double amount { get; set; }
        public double financedAmount { get; set; }
        public double amount_usd { get; set; }
        public double rate { get; set; }
        public double service_fee { get; set; }
        public string currency { get; set; }
    }


    public class ParametrosCashea2
    {
        public string username { get; set; }
        public string token { get; set; }
        public int idbranch { get; set; }
        public string codestall { get; set; }
        public string destinationid { get; set; }
        public string invoicenumber { get; set; }
        public string orden { get; set; }
    }

    public class cData
    {
        public cMerchantIdentify merchant_identify { get; set; }
        public cTransactionC2pResponse transaction_c2p_response { get; set; }
    }

    public class cMerchantIdentify
    {
        public int integratorId { get; set; }
        public int merchantId { get; set; }
        public string terminalId { get; set; }
    }

    public class Respuesta_Cashea_1
    {
        public cData data { get; set; }
    }

    public class cTransactionC2pResponse
    {
        public string processing_date { get; set; }
        public string trx_status { get; set; }
        public string trx_internal_status { get; set; }
        public string trx_type { get; set; }
        public string authorization_code { get; set; }
        public string payment_method { get; set; }
        public string invoice_number { get; set; }
        public double invoice_amount { get; set; }
        public double service_fee { get; set; }
        public string currency { get; set; }
    }

    public class ParametrosCashea_1
    {
        public string username { get; set; }
        public string token { get; set; }
        public int idbranch { get; set; }
        public string codestall { get; set; }
        public string destinationid { get; set; }
        public string invoicenumber { get; set; }
        public double amount { get; set; }
    }
    public class cCashea
    {
        public async Task<string>Cashea_1(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laId, string laFactura, double elMonto)
        {
            string mdToken = ClsClearSitef.MD5Hash(elToken);
            HttpClient client = new HttpClient();
            //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elURL);
            HttpRequestMessage request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(elURL),
                Headers =
                {
                    { "X-Version", "1" },
                    { HttpRequestHeader.ContentType.ToString(), "application/json" },
                    { HttpRequestHeader.Authorization.ToString(), elToken }

                }
            };
            var ParametrosCashea_1 = new ParametrosCashea_1
            {
                username = elUsuario,
                token = mdToken,
                idbranch = elIdBranch,
                codestall = elCodeStall,
                destinationid = laId,
                invoicenumber = laFactura,
                amount = elMonto
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosCashea_1);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string ResponseBody = await response.Content.ReadAsStringAsync();
            //string elMensaje = "";
            string nl = System.Environment.NewLine;
            if (ResponseBody.Contains("error_code") == false)
            {
                Respuesta_Cashea_1 respuesta = JsonConvert.DeserializeObject<Respuesta_Cashea_1>(ResponseBody);
                if (respuesta.data.transaction_c2p_response.trx_status == "SCAN_NOW")
                {
                    return ("POR FAVOR ESCANEE EL CODIGO QR;" + respuesta.data.transaction_c2p_response.authorization_code);
                }
                else
                {
                    return (respuesta.data.transaction_c2p_response.trx_status);
                };
            }
            else
            {
                return "ERROR";
            };
        }
        public async Task<string>Cashea_2(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laId, string laFactura, string laOrden)
        {
            string mdToken = ClsClearSitef.MD5Hash(elToken);
            HttpClient client = new HttpClient();
            //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elURL);
            HttpRequestMessage request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(elURL),
                Headers =
                {
                    { "X-Version", "1" },
                    { HttpRequestHeader.ContentType.ToString(), "application/json" },
                    { HttpRequestHeader.Authorization.ToString(), elToken }

                }
            };
            var ParametrosCashea2 = new ParametrosCashea2
            {
                username = elUsuario,
                token = mdToken,
                idbranch = elIdBranch,
                codestall = elCodeStall,
                destinationid = laId,
                invoicenumber = laFactura,
                orden = laOrden
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosCashea2);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string ResponseBody = await response.Content.ReadAsStringAsync();
            if (ResponseBody.Contains("error_code") == false)
            {
                RespuestaCashea2 respuesta = JsonConvert.DeserializeObject<RespuestaCashea2>(ResponseBody);
                if (respuesta.data.transaction_c2p_response.trx_status == "SUCCESS_CONFIRMATION" || respuesta.data.transaction_c2p_response.trx_status == "SUCCESS_CANCELLATION")
                {
                    return (("CONFIRMADO;") + Convert.ToString(respuesta.data.transaction_c2p_response.amount) + ";" + Convert.ToString(respuesta.data.transaction_c2p_response.amount_usd));
                }
                else
                {
                    return ("error"); // Convert.ToString(respuesta.data.transaction_c2p_response.trx_status));   
                };
            }
            else
            {
                return "ERROR";
            };
        }
        public async Task<string>Cashea_3(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laId, string laFactura, double elMonto, string laOrden)
        {
            string mdToken = ClsClearSitef.MD5Hash(elToken);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(elURL),
                Headers =
                {
                    { "X-Version", "1" },
                    { HttpRequestHeader.ContentType.ToString(), "application/json"},
                    { HttpRequestHeader.Authorization.ToString(), elToken}
                }
            };
            var ParametrosCashea3 = new ParametrosCashea3
            {
                username = elUsuario,
                token = mdToken,
                idbranch = elIdBranch,
                codestall = elCodeStall,
                destinationid = laId,
                invoicenumber = laFactura,
                amount = elMonto,
                orden = laOrden
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosCashea3);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string ResponseBody = await response.Content.ReadAsStringAsync();
            if (ResponseBody.Contains("error_code") == false)
            {
                RespuestaCashea3 respuesta = JsonConvert.DeserializeObject<RespuestaCashea3>(ResponseBody);
                if (respuesta.data.transaction_c2p_response.trx_status == "SUCCESS_ORDEN")
                {
                    return ("CONFIRMADO"); // + Convert.ToString(respuesta.data.transaction_c2p_response.amount));
                }
                else
                {
                    return ("error"); // Convert.ToString(respuesta.data.transaction_c2p_response.trx_status));   
                };
            }
            else
            {
                return "ERROR";
            };

        }
    }
}