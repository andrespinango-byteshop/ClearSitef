using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Net;
using System.Windows.Forms;
using System.Runtime.Serialization.Formatters;

namespace ClearSitef
{ 
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Data
{
    public MerchantIdentify merchant_identify { get; set; }
    public ErrorList error_list { get; set; }
}

public class ErrorList
{
    public string error_code { get; set; }
    public string description { get; set; }
}

public class MerchantIdentify
{
    public int integratorId { get; set; }
    public int merchantId { get; set; }
    public string terminalId { get; set; }
}

    public class eData
    {
        public MerchantIdentify merchant_identify { get; set; }
        public TransactionC2pResponse transaction_c2p_response { get; set; }
    }
    public class RespuestaError 
    { 
        public Data data { get; set; }
    }

    public class RespuestaVuelto
    {
        public eData data { get; set; }
    }

    public class TransactionC2pResponse
    {
        public string processing_date { get; set; }
        public string trx_status { get; set; }
        public string trx_internal_status { get; set; }
        public string trx_type { get; set; }
        public string authorization_code { get; set; }
        public string payment_method { get; set; }
        public long payment_reference { get; set; }
        public string invoice_number { get; set; }
        public double amount { get; set; }
        public double service_fee { get; set; }
        public string currency { get; set; }
        public string ticket { get; set; }
    }

    public class ParametrosVuelto
    {
        public string username { get; set; }
        public string token { get; set; }
        public int idbranch { get; set; }
        public string codestall { get; set; }
        public string destinationid { get; set; }
        public string destinationmobilenumber { get; set; }
        public int destinationbank { get; set; }
        public int issuingbank { get; set; }
        public string invoicenumber { get; set; }
        public double amount { get; set; }

    }
    

    public class cVueltoElectronico
    {
        public async Task<string> EmitirVueltoAPI(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string elId, string elTelefono, int elBancoR, int elBancoE, string laFactura, double elMonto)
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
                    {HttpRequestHeader.ContentType.ToString(), "application/json" },
                    { HttpRequestHeader.Authorization.ToString(), elToken }

                }
            };
            var ParametrosVuelto = new ParametrosVuelto
            {
                username = elUsuario,
                token = mdToken,
                idbranch = elIdBranch,
                codestall = elCodeStall,
                destinationid = elId,
                destinationmobilenumber = elTelefono,
                destinationbank = elBancoR,
                issuingbank = elBancoE,
                invoicenumber = laFactura,
                amount = elMonto
            };
            
            string JsonParametros = JsonConvert.SerializeObject(ParametrosVuelto);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
               string elMensaje = "";
                string nl = System.Environment.NewLine;
            //MessageBox.Show(responseBody);
            if (responseBody.Contains("error_code") == false)
            {
                RespuestaVuelto respuesta = JsonConvert.DeserializeObject<RespuestaVuelto>(responseBody);
                //laDataToken DataToken = JsonConvert.DeserializeObject<laDataToken>(respuesta.data);
                if (respuesta.data.transaction_c2p_response.trx_status == "approved")
                {
                    elMensaje =  "MONTO              : " + respuesta.data.transaction_c2p_response.amount + nl;
                    elMensaje += "CODIGO AUTORIZACION: " + respuesta.data.transaction_c2p_response.authorization_code + nl;
                    elMensaje += "MONEDA             : " + respuesta.data.transaction_c2p_response.currency + nl;
                    elMensaje += "NUMERO FACTURA     : " + respuesta.data.transaction_c2p_response.invoice_number + nl;
                    elMensaje += "MEDIO PAGO         : " + respuesta.data.transaction_c2p_response.payment_method + nl;
                    elMensaje += "NUMERO REFERENCIA  : " + respuesta.data.transaction_c2p_response.payment_reference + nl;
                    elMensaje += "FECHA TRANSACCION  : " + respuesta.data.transaction_c2p_response.processing_date + nl;
                    elMensaje += "RECARGOS           : " + respuesta.data.transaction_c2p_response.service_fee + nl;
                    elMensaje += "STATUS INTERNO     : " + respuesta.data.transaction_c2p_response.trx_internal_status + nl;
                    elMensaje += "STATUS             : " + respuesta.data.transaction_c2p_response.trx_status + nl;
                    elMensaje += "TIPO               : " + respuesta.data.transaction_c2p_response.trx_type + nl;
                    MessageBox.Show(elMensaje);
                    return Convert.ToString(respuesta.data.transaction_c2p_response.ticket);

                }
                else
                {
                
                    return Convert.ToString(respuesta.data.transaction_c2p_response);

                }
            }
            else
            {
                string ELJson = responseBody.Replace("[", "");
                ELJson = ELJson.Replace("]", "");
                var respuesta = JsonConvert.DeserializeObject<RespuestaError>(ELJson);
                MessageBox.Show(respuesta.data.error_list.description);
                elMensaje = "ERROR:" + Convert.ToString(respuesta.data.error_list.error_code + System.Environment.NewLine + respuesta.data.error_list.description);
                 return Convert.ToString(elMensaje);
            }
        }
    }
}
