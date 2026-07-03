using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ClearSitef
{
    public class cCasheaV2
    {
        public class DataErrorComunicacion
        {
            public string message { get; set; }
        }

        public class roErrorComunicacion
        {
            public int code { get; set; }
            public string status { get; set; }
            public DataErrorComunicacion data { get; set; }
        }
        public class DatosErrorRespuesta
        {
            public string message { get; set; }
        }

        public class roErrorRespuesta
        {
            public int code { get; set; }
            public string status { get; set; }
            public List<DatosErrorRespuesta> data { get; set; }
        }

        public class RoObtenerCajas
        {
            [JsonProperty("code")]
            public int? Code { get; set; }

            [JsonProperty("status")]
            public string Status { get; set; }

            [JsonProperty("data")]
            public DataObtenerCajas Data { get; set; }

        }

        /// <summary>
        /// Data model class
        /// Generated from JSON
        /// </summary>
        public class DataObtenerCajas
        {
            [JsonProperty("pointOfSales")]
            public List<PointOfSale> PointOfSales { get; set; }

        }

        /// <summary>
        /// PointOfSale model class
        /// Generated from JSON
        /// </summary>
        public class PointOfSale
        {
            [JsonProperty("uuid")]
            public Guid? Uuid { get; set; }

            [JsonProperty("name")]
            public string Name { get; set; }

        }
        public class ObtenerCajas
        {
            public string username { get; set; }
            public string token { get; set; }
            public int idBranch { get; set; }
            public string codeStall { get; set; }
            public string action { get; set; }
        }
        public async Task<string> CajaCashea(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laAccion)
        {
            string mdToken = ClsClearSitef.MD5Hash(elToken);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(elURL),
                Headers =
                {
                    {"X-Version", "1" },
                    {"Content-Type", "application/json"},
                }
            };
            var ParametrosSolicitud = new ObtenerCajas
            {
                username = elUsuario,
                token = mdToken,
                idBranch = elIdBranch,
                codeStall = elCodeStall,
                action = laAccion
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosSolicitud);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string l = "";
            string ResponseBody = await response.Content.ReadAsStringAsync();
            if (ResponseBody.Contains("OK") == true)
            {
                RoObtenerCajas RespuestaCajas = JsonConvert.DeserializeObject<RoObtenerCajas>(ResponseBody);
                foreach(var caja in RespuestaCajas.Data.PointOfSales)
                {
                    l += caja.Name + ";" + caja.Uuid + "|";
                }
                return l;

            }else if(ResponseBody.Contains("ERROR") == true)
            {
                if (ResponseBody.Contains("400") == true) {
                    roErrorRespuesta respuestaError = JsonConvert.DeserializeObject<roErrorRespuesta>(ResponseBody);
                    foreach (var elError in respuestaError.data)
                    {
                        l += elError.message + "|";
                        return l;
                    }
                }
                if (ResponseBody.Contains("500") == true)
                {
                    roErrorComunicacion respuestaError = JsonConvert.DeserializeObject<roErrorComunicacion>(ResponseBody);
                    return respuestaError.data.message;
                }
            }
            return "ERROR";

        }
    }
}
