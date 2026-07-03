using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ClearSitef
{
    public class laDataToken 
    { 
        public string username {  get; set; }
        public string token { get; set; }
        public int idTypeUser {  get; set; }
    }
    public class LaRespuestaToken
    {
        public string code { get; set; }
        public string status { get; set; }
        public class data
        {
            public string username { get; set; }
            public string token { get; set; }
            public double idTypeUser { get; set; }
        }
        public data Data {get; set;}
    }
    public class ParametrosToken
    {
        public string username { get; set; }
        public string password { get; set; }
    }
    public class cTokenAPI
    {
        
        //public async Task<string> TokenApi(string elUrl, string elUsuario, string laClave)
        public async Task<string> TokenApi(string elUrl, string elUsuario, string laClave)
        {

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(elUrl),
                Headers =
                {
                    { "X-Version", "1" },
                    {HttpRequestHeader.ContentType.ToString(), "application/json" }

                }
            };
            var ParametrosToken = new ParametrosToken
            {
                username = elUsuario,
                password = laClave
            };
            string JsonParametros = JsonConvert.SerializeObject(ParametrosToken);
            
            //var client = new RestClient(elUrl);
            //var request = new RestRequest();
            //request.Method = Method.Post;
            //request.AddHeader("cache-control", "no-cache");
            //request.AddParameter("application/json", JsonParametros, ParameterType.RequestBody);
            request.Content = new StringContent(JsonParametros);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            //IRestResponse ResponseBody = client.Execute(request);
            //MessageBox.Show(responseBody);
            LaRespuestaToken respuesta = JsonConvert.DeserializeObject<LaRespuestaToken>(responseBody);
            //laDataToken DataToken = JsonConvert.DeserializeObject<laDataToken>(respuesta.data);
            if (respuesta.status == "OK")
            {
                    return respuesta.Data.token;
             
            }
            else
            {
                MessageBox.Show("ERROR TOKEN API");
                return("ERROR " + respuesta.status);
            }
        }
    }
}
