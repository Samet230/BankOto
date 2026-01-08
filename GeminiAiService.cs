using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;

namespace BankaOto
{
    public class GeminiAiService : IAiService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;
        // OpenRouter Base URL
        private const string ApiUrl = "https://openrouter.ai/api/v1/chat/completions";

        public GeminiAiService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            // OpenRouter için gerekli başlıklar
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            // İsteğe bağlı site bilgileri
            _httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "https://github.com/smt1s/BankaOto");
            _httpClient.DefaultRequestHeaders.Add("X-Title", "BankaOto Desktop App");
        }

        public async Task<string> AnalizEtAsync(Musteri musteri, List<Hareket> sonIslemler, string kullaniciSorusu)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return "Hata: API Anahtarı eksik. Lütfen ayarlardan API anahtarınızı giriniz.";
            }

            try
            {
                var systemPrompt = SystemPromptHazirla(musteri, sonIslemler);
                
                // OpenRouter (OpenAI Uyumlu) Request Body
                var requestBody = new
                {
                    model = "google/gemini-2.0-flash-exp:free", // Kullanıcının istediği model
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = kullaniciSorusu }
                    }
                };

                var jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(ApiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    return $"API Hatası: {response.StatusCode} - {errorMsg}";
                }

                var responseString = await response.Content.ReadAsStringAsync();
                
                // OpenAI Uyumlu Response Parsing
                using (JsonDocument doc = JsonDocument.Parse(responseString))
                {
                    var root = doc.RootElement;
                    if (root.TryGetProperty("choices", out JsonElement choices) && choices.GetArrayLength() > 0)
                    {
                        var firstChoice = choices[0];
                        if (firstChoice.TryGetProperty("message", out JsonElement message) &&
                            message.TryGetProperty("content", out JsonElement contentElem))
                        {
                            return contentElem.GetString() ?? "Yanıt alınamadı.";
                        }
                    }
                }

                return "Beklenmeyen yanıt formatı.";
            }
            catch (Exception ex)
            {
                return $"Bir hata oluştu: {ex.Message}";
            }
        }
        
        private string SystemPromptHazirla(Musteri musteri, List<Hareket> islemler)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Sen yardımsever ve bilgili bir finansal asistansın. Adın 'BankaOto Asistan'.");
            sb.AppendLine("Aşağıdaki müşteri verilerine dayanarak kullanıcının sorusunu Türkçe olarak ve samimi bir dille cevapla.");
            sb.AppendLine("Finansal tavsiye verirken dikkatli ol ve kesin yatırım tavsiyesi olmadığını belirt.");
            sb.AppendLine();
            
            sb.AppendLine("--- MÜŞTERİ BİLGİLERİ ---");
            sb.AppendLine($"Ad: {musteri.Ad}"); 
            sb.AppendLine($"Mevcut Bakiye: {musteri.Bakiye:C2}");
            sb.AppendLine();

            sb.AppendLine("--- SON İŞLEMLER ---");
            if (islemler != null && islemler.Count > 0)
            {
                foreach (var islem in islemler)
                {
                    sb.AppendLine($"- {islem.ToString()}");
                }
            }
            else
            {
                sb.AppendLine("Henüz işlem kaydı yok.");
            }
            return sb.ToString();
        }

        public async Task<bool> BaglantiKontrolAsync()
        {
            // Basit bir "Merhaba" isteği ile test edilebilir
            // Şimdilik true varsayalım, detaylı implementasyon eklenebilir
            return !string.IsNullOrEmpty(_apiKey);
        }


    }
}
