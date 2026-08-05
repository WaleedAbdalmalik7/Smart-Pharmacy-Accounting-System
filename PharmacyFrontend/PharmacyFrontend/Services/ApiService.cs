//Services/ApiService
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace PharmacyFrontend.Services
{
    public class ApiService
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string BaseUrl = "http://localhost:8000";
        static ApiService()
        {
            _httpClient.BaseAddress = new Uri(BaseUrl);
            _httpClient.Timeout = TimeSpan.FromMinutes(5);
        }


        public async Task<JObject> GetDataAsync(string endpoint)
        {
            try
            {
                
                var response = await _httpClient.GetAsync(endpoint);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JObject.Parse(json);
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل الاتصال بـ API: {ex.Message}");
            }
        }
    }
}