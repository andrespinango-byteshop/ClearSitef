using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ClearSitef
{
   
        public class elZelle
        {
            public string username { get; set; }
            public string token { get; set; }
            public int idbranch { get; set; }
            public string codestall { get; set; }
            public double amount { get; set; }
            public int destinationbank { get; set; }
            public string authorizationcode { get; set; }
            public string sequentialnumber { get; set; }
            public string phonenumber { get; set; }
            public string trxdate { get; set; }
        }
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class DataZelle
        {
            public MerchantIdentifyZelle merchant_identifyZelle { get; set; }
            public TransactionListZelle transaction_listZelle { get; set; }
            public List<ErrorListZelle> error_listZelle { get; set; }
            public string marcada { get; set; }
        }

        public class ErrorListZelle
        {
        }

        public class MerchantIdentifyZelle
        {
            public int integratorId { get; set; }
            public int merchantId { get; set; }
            public string terminalId { get; set; }
        }

        public class RootZelle
        {
            public DataZelle dataZelle { get; set; }
        }

        public class TransactionListZelle
        {
            public string trx_date { get; set; }
            public string trx_type { get; set; }
            public string authorization_code { get; set; }
            public string payment_reference { get; set; }
            public string sequential_number { get; set; }
            public string payment_method { get; set; }
            public string sender_name { get; set; }
            public string destination_bank { get; set; }
            public string phone_number { get; set; }
            public string currency { get; set; }
            public double amount { get; set; }
            public int destination_bank_id { get; set; }
        }
    public class cZelleSitef
    {
        public async Task<string> VerificarZelle(string elUrl, string elUsuario, string elToken, int elIdBranch, string elCodeStall, int elBancoDestino, string laReferencia, double elMonto, string elTelefono, string elNumeroSecuencial, string laFecha)
        {
            string mdToken = ClsClearSitef.MD5Hash(elToken);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(elUrl),
                Headers = {
                    { "X-Version", "1" },
                    {HttpRequestHeader.ContentType.ToString(), "application/json" },
                    { HttpRequestHeader.Authorization.ToString(), elToken }
                }
            };
            var elZelle = new elZelle
            {
                username = elUsuario,
                token = mdToken,
                idbranch = elIdBranch,
                codestall = elCodeStall,
                destinationbank = elBancoDestino,
                authorizationcode = laReferencia,
                amount = elMonto,
                phonenumber = elTelefono,
                sequentialnumber = elNumeroSecuencial,
                trxdate = laFecha
            };
            string JsonParametros = JsonConvert.SerializeObject(elZelle);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            string elMensaje;
            string nl = System.Environment.NewLine;
            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            if(responseBody == "{}") { return Convert.ToString("ERROR"); }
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
                RootZelle respuesta = JsonConvert.DeserializeObject<RootZelle>(ELJson);
                if (respuesta.dataZelle.marcada == "verified")
                {
                    //MessageBox.Show("PAGO MOVIL PREVIAMENTE REGISTRADO");
                    return ("ERROR: COMPORBANTE DUPLICADO");
                }
                else
                {
                    elMensaje = "MONTO:               " + Convert.ToString(respuesta.dataZelle.transaction_listZelle.amount) + nl;
                    //MessageBox.Show(elMensaje);
                    return Convert.ToString(elMensaje);
                }
            }
        }


    }
}
