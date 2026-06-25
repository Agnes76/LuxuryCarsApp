using LuxuryCarsApp.Services.Interfaces;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace LuxuryCarsApp.Services.Implementations
{
    public class HttpService : IHttpService
    {
        private readonly HttpClient _httpClient;
        public HttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public HttpClient CreateClient()
        {
            _httpClient.BaseAddress = new Uri("https://luxurycarsapi-e5ddc6fzbxghg9h5.uaenorth-01.azurewebsites.net/");
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return _httpClient;
        }

        public async Task<TRes> Get<TRes>(string url) where TRes : class
        {
            var htpClient = CreateClient();
            var httpReq = new HttpRequestMessage(HttpMethod.Get, url);
            var httpResponse = await htpClient.SendAsync(httpReq);

            var stringResponse = await httpResponse.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<TRes>(stringResponse);
            return result;
        }

        public async Task<TRes> Add<TReq, TRes>(TReq reqModel, string url) where TReq : class
                                               where TRes : class
        {
            var htpClient = CreateClient();
            var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(JsonConvert.SerializeObject(reqModel), null, "application/json")
            };

            var httpResponse = await htpClient.SendAsync(req);
            var stringRes = await httpResponse.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<TRes>(stringRes);
            return result;
        }

        public void Put()
        {

        }

        public void Delete()
        {

        }
    }
}
