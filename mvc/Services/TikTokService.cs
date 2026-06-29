using System.Text;
using System.Text.Json;
using TikTokTopup.Models;

namespace TikTokTopup.Services
{
    public class TikTokService : ITikTokService
    {
        private readonly HttpClient _http;

        public TikTokService(HttpClient http)
        {
            _http = http;
        }

        public async Task<VerifyResponse?> VerifyAsync(string username)
        {
            var sessionId = Guid.NewGuid().ToString("N")[..8];
            var uuid = Guid.NewGuid().ToString("N")[..12];

            var body = JsonSerializer.Serialize(new
            {
                username = username,
                sessionId = sessionId,
                uuid = uuid
            });

            var content = new StringContent(body, Encoding.UTF8, "application/json");

            try
            {
                var response = await _http.PostAsync("/api/verify", content);
                var json = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Response: {json}");

                if (!response.IsSuccessStatusCode && response.StatusCode != System.Net.HttpStatusCode.Created)
                {
                    return new VerifyResponse
                    {
                        Success = false,
                        Message = response.StatusCode == System.Net.HttpStatusCode.TooManyRequests
                            ? "يرجى الانتظار دقيقة قبل المحاولة مرة أخرى"
                            : "حدث خطأ في الاتصال، حاولي مرة أخرى"
                    };
                }

                var result = JsonSerializer.Deserialize<VerifyResponse>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                Console.WriteLine($"Avatar direct: {result?.Avatar}");
                Console.WriteLine($"Storage obj: {result?.Storage}");
                Console.WriteLine($"Storage avatar: {result?.Storage?.Avatar}");

                if (result != null)
                {
                    result.SessionId = sessionId;
                    result.Uuid = uuid;
                }

                return result;
            }
            catch
            {
                return new VerifyResponse
                {
                    Success = false,
                    Message = "حدث خطأ في الاتصال، حاولي مرة أخرى"
                };
            }
        }
    }
}