using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace ConsoleLogicAppsEmail.Services
{
    public class ServiceEmail
    {
        private MediaTypeWithQualityHeaderValue header;
        private string url;

        public ServiceEmail()
        {
            header = new MediaTypeWithQualityHeaderValue("application/json");
            url = "https://prod-30.switzerlandnorth.logic.azure.com:443/workflows/47d7294989dd4f378a0394c886a058a7/triggers/When_an_HTTP_request_is_received/paths/invoke?api-version=2016-10-01&sp=%2Ftriggers%2FWhen_an_HTTP_request_is_received%2Frun&sv=1.0&sig=f5WycF4sHAIQO_imuCANFh-iMDmH95vsLsb8oDcA7D8";
        }

        public async Task SendEmailAsync(string email, string asunto, string mensaje)
        {
            var model = new
            {
                email = email,
                asunto = asunto,
                mensaje = mensaje
            };

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(header);

                string json = JsonConvert.SerializeObject(model);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
            }
        }
    }
}
