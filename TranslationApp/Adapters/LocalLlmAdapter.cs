using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Translation.LocalAI;

namespace Translation.Adapters
{
    public class LocalLlmAdapter : ITranslator
    {
        private readonly HttpClient _http = new HttpClient();
        private readonly string _baseUrl;
        private readonly string _model;
        private readonly int _timeoutMs;
        private readonly int _maxRetries;

        public LocalLlmAdapter(
            string model = "qwen2.5:3b-instruct",
            string baseUrl = "http://localhost:11434",
            int timeoutMs = 20000,
            int maxRetries = 1)
        {
            _model = model;
            _baseUrl = baseUrl.TrimEnd('/');
            _timeoutMs = timeoutMs;
            _maxRetries = maxRetries;
        }

        public async Task<string> TranslateAsync(string term, string fromLang, string toLang, string context)
        {
            string system = $"Je bent een nauwkeurige vertaler van {fromLang} naar {toLang}. " +
                            "Geef uitsluitend de vertaalde tekst terug, zonder uitleg of extra tekens.";

            if (!string.IsNullOrWhiteSpace(context))
                system += $" Domeincontext: {context}.";

            string user = term ?? string.Empty;

            var payload = new
            {
                model = _model,
                messages = new object[]
                {
                    new { role = "system", content = system },
                    new { role = "user", content = user }
                },
                stream = false
            };

            string json = JsonConvert.SerializeObject(payload);

            int attempts = 0;
            while (true)
            {
                attempts++;
                try
                {
                    using (var req = new HttpRequestMessage(HttpMethod.Post, _baseUrl + "/api/chat"))
                    {
                        req.Content = new StringContent(json, Encoding.UTF8, "application/json");

                        HttpResponseMessage res = await _http.SendAsync(req);
                        string body = await res.Content.ReadAsStringAsync();

                        if (!res.IsSuccessStatusCode)
                        {
                            return "HTTP " + (int)res.StatusCode + ": " + body;
                        }

                        JObject doc = JObject.Parse(body);
                        string content = (string)doc["message"]["content"];
                        return content?.Trim().Trim('"', '“', '”', '‘', '’').Trim();
                    }
                }
                catch when (attempts <= _maxRetries)
                {
                    await Task.Delay(300);
                    continue;
                }
            }
        }
    }
}
