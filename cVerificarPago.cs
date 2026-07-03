using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Net;
using System.Windows;
using System.Windows.Documents;

namespace ClearSitef
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class vData
    {
        public vMerchantIdentify merchant_identify { get; set; }
        public vErrorList error_list { get; set; }
    }

    public class vErrorList
    {
        public string error_code { get; set; }
        public string description { get; set; }
    }

    public class vMerchantIdentify
    {
        public int integratorId { get; set; }
        public int merchantId { get; set; }
        public string terminalId { get; set; }
    }

    public class ValidacionError
    {
        public vData data { get; set; }
    }
    public class rvData
    {
        public vMerchantIdentify merchant_identify { get; set; }
        public TransactionList transaction_list { get; set; }
        public string marcada { get; set; }
    }

    public class RespuestaVerificacion
    {
        public rvData data { get; set; }
    }

    public class TransactionList
    {
        public string trx_date { get; set; }
        public string trx_type { get; set; }
        public string authorization_code { get; set; }
        public long payment_reference { get; set; }
        public string invoice_number { get; set; }
        public string payment_method { get; set; }
        public string origin_mobile_number { get; set; }
        public string destination_mobile_number { get; set; }
        public string destination_id { get; set; }
        public string currency { get; set; }
        public double amount { get; set; }
        public string destination_bank_id { get; set; }
        public string ticket { get; set; }
    }
    public class ParametrosVerificacion
    {
        public string username { get; set; }
        public string token { get; set; }
        public int idbranch { get; set; }
        public string codestall { get; set; }
        public double amount { get; set; }
        public string paymentreference { get; set; }
        public string telefonoDebito { get; set; }
        public int origenbank { get; set; }
        public string invoicenumber { get; set; }
        public int receivingbank { get; set; }
        public string trxdate { get; set; }
    }

    public class cVerificarPago
    {

       
       
        public async Task<string> VerificarPagoAPI(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, double elMonto, string laReferencia, string elTelefono, int elBancoE, string laFactura, int elBancoR, string laFecha)
        {
            string mdToken = ClsClearSitef.MD5Hash(elToken);
            HttpClient client = new HttpClient();
            // HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, elURL);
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
            var ParametrosVerificacion = new ParametrosVerificacion
            {
                username = elUsuario,
                token = mdToken,
                idbranch = elIdBranch,
                codestall = elCodeStall,
                amount = elMonto,
                paymentreference = laReferencia,
                telefonoDebito = elTelefono,
                origenbank = elBancoE,
                invoicenumber = laFactura,
                receivingbank = elBancoR,
                trxdate = laFecha
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosVerificacion);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            string elMensaje = "";
            string nl = System.Environment.NewLine;
            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            if (responseBody == "{}") { return Convert.ToString("ERROR"); }
            //MessageBox.Show(responseBody);
            ///RespuestaVerificacion respuesta = JsonConvert.DeserializeObject<RespuestaVerificacion>(responseBody);
            //laDataToken DataToken = JsonConvert.DeserializeObject<laDataToken>(respuesta.data);
            if (responseBody.Contains("error_code") == true)
            {
                string ELJson = responseBody.Replace("[", "");
                ELJson = ELJson.Replace("]", "");
                ValidacionError respuesta = JsonConvert.DeserializeObject<ValidacionError>(ELJson);
                //MessageBox.Show(respuesta.data.error_list.description);
                elMensaje = "ERROR:" + Convert.ToString(respuesta.data.error_list.error_code + System.Environment.NewLine + respuesta.data.error_list.description);
                return Convert.ToString(elMensaje);
            }
            else 
            {
                string ELJson = responseBody.Replace("[", "");
                ELJson = ELJson.Replace("]", "");
                RespuestaVerificacion respuesta = JsonConvert.DeserializeObject<RespuestaVerificacion>(ELJson);
                if (respuesta.data.marcada == "verified")
                {
                    //MessageBox.Show("PAGO MOVIL PREVIAMENTE REGISTRADO");
                    return ("ERROR: COMPORBANTE DUPLICADO");
                }
                else
                {
                    elMensaje = "MONTO:               " + Convert.ToString(respuesta.data.transaction_list.amount) + nl;
                    elMensaje += "NUMERO FACTURA:      " + respuesta.data.transaction_list.invoice_number + nl;
                    elMensaje += "CODIGO AUTORIZACION: " + respuesta.data.transaction_list.authorization_code + nl;
                    elMensaje += "MONEDA:              " + respuesta.data.transaction_list.currency + nl;
                    elMensaje += "CODIGO AUTORIZACION: " + respuesta.data.transaction_list.authorization_code + nl;
                    elMensaje += "TELEFONO ORIGEN:     " + respuesta.data.transaction_list.origin_mobile_number + nl;
                    elMensaje += "BANCO DESTINO:       " + respuesta.data.transaction_list.destination_bank_id + nl;
                    elMensaje += "DOCUMENTO DESTINO:   " + respuesta.data.transaction_list.destination_id + nl;
                    elMensaje += "TELEFONO DESTINO:    " + respuesta.data.transaction_list.destination_mobile_number + nl;
                    elMensaje += "MEDIO PAGO:          " + respuesta.data.transaction_list.payment_method + nl;
                    elMensaje += "REFERENCIA:          " + respuesta.data.transaction_list.payment_reference + nl;
                    elMensaje += "FECHA TRANSACCION:   " + respuesta.data.transaction_list.trx_date + nl;
                    elMensaje += "TIPO TRANSACCION:    " + respuesta.data.transaction_list.trx_type + nl;
                    //MessageBox.Show(elMensaje);
                    return Convert.ToString(respuesta.data.transaction_list.ticket);
                }
            }
        }
    }
}
