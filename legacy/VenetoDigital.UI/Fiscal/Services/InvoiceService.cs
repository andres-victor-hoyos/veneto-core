using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.Fiscal.Entities;
using Error = VenetoDigital.Fiscal.Entities.Error;

namespace VenetoDigital.UI.Fiscal.Services
{
    public class InvoiceService : IInvoiceService
    {
        private SimpleCache<string> cache;
        public InvoiceService()
        {
            cache = new SimpleCache<string>(TimeSpan.FromMinutes(120));
        }

        // Diccionario para almacenar las urls de la API
        // 1: /api/onlineinvoicenoitems facturacion sin items
        // 2: /api/onlineinvoice facturacion con items
        private readonly Dictionary<string, string> urls = new Dictionary<string, string>
        {
            {
                Constantes.afipServicioSinItems, "/api/onlineinvoicenoitems"
            },
            {
                 Constantes.afipServicioConItems, "/api/onlineinvoice"
            }
        };


        private string GetServicePath()
        {
            return urls[FiscalInfo.Default.ServicioDeAfip];
        }


        public async Task<InvoiceResponse> CreateInvoice(Invoice invoice)
        {
            // Crear una instancia de HttpClient
            using (HttpClient client = new HttpClient())
            {
                try
                {

                    string uri = GetUrl(true) + GetServicePath();
                    HttpResponseMessage response = await client.PostAsJsonAsync(uri, invoice);
                                    
                    return response.Content.ReadAsAsync<InvoiceResponse>().Result;


                }
                catch (Exception ex)
                {
                    return new InvoiceResponse()
                    {
                        Errors = new List<Error>()
                        {
                               new Error() {
                                Code = 500,
                                Message = "Error al hacer la llamada a la API. " + ex.Message 
                               }
                            },
                    };
                }
            }
        }

        public bool UpdateConfig(IList<Config> configs)
        {
            // Crear una instancia de HttpClient
            using (HttpClient client = new HttpClient())
            {
                try
                {

                    string uri = GetUrl(false) + "/api/config";

                    string json = JsonConvert.SerializeObject(configs);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = client.PutAsync(uri, content).Result;

                    return response.IsSuccessStatusCode;

                }
                catch
                {
                    return false;
                }
            }
        }


        public List<Config> GetAllConfigs()
        {
            // Crear una instancia de HttpClient
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string uri = GetUrl(false) + "/api/config";

                    HttpResponseMessage response = client.GetAsync(uri).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        // Leer la respuesta como una cadena de texto
                        string responseBody = response.Content.ReadAsStringAsync().Result;
                        // Deserializar la respuesta JSON en una lista de objetos Config
                        return JsonConvert.DeserializeObject<List<Config>>(responseBody);
                    }
                    else
                    {
                        // Manejar el caso en que la solicitud no fue exitosa
                        return null;
                    }
                }
                catch
                {
                    return null;
                }
            }
        }

        private string GetUrl(bool checkCache)
        {


            ConfiguracionBiz configBiz = new ConfiguracionBiz();

            if (checkCache)
            {
                string url = cache.Get(Configuracion.ApiUrl);

                if (string.IsNullOrEmpty(url))
                {
                    url = configBiz.GetByNombre(Configuracion.ApiUrl);
                    cache.Add(Configuracion.ApiUrl, url);
                }

                return url;
            }
            else
            {
                return configBiz.GetByNombre(Configuracion.ApiUrl);
            }

        }

    }
}
