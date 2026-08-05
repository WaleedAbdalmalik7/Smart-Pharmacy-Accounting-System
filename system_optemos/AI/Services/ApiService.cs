using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http;

using Newtonsoft.Json.Linq;
namespace system_optemos.AI.Services
{
    public class ApiService
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string BaseUrl = "http://localhost:8000";
        static ApiService()
        {
            //تعيين العنوان الأساسي لجميع طلبات HTTP
            _httpClient.BaseAddress = new Uri(BaseUrl);
            //	تحديد الحد الأقصى للانتظار عند إرسال طلب واستقبال رد
            //TimeSpan تمثيل مدة زمنية
            _httpClient.Timeout = TimeSpan.FromMinutes(5);
        }
//- BaseAddress: يوفر عليك تكرار كتابة الرابط الأساسي في كل طلب.
//- Timeout: يحمي برنامجك من الانتظار غير المحدود إذا كان السيرفر بطيء أو لا يستجيب.


        //يستدعي بيانات من الواجهة الخلفية
        public async Task<JObject> GetDataAsync(string endpoint)
        {
            try
            {
                //يرسل طلب GET إلى نقطة النهاية المحددة ويضمن نجاح الاستجابة
                var response = await _httpClient.GetAsync(endpoint);
                
                response.EnsureSuccessStatusCode();
                //يقرا الرد كنص ويحولها إلى كائن JSON باستخدام JObject.Parse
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