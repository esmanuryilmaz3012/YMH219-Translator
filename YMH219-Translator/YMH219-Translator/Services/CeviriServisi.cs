using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services
{
    public class CeviriServisi
    {
        private static readonly HttpClient _istemci = new HttpClient();

        public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            string adres = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(metin)}&langpair={kaynakDil}|{hedefDil}";
            string json = await _istemci.GetStringAsync(adres);
            var yanit = JsonSerializer.Deserialize<MyMemoryYanit>(json);
            if (yanit == null || yanit.ResponseStatus != 200 || yanit.QuotaFinished)
            {
                throw new HttpRequestException("Günlük çeviri limitine ulaşıldı veya servis yanıt vermedi.");
            }
            return yanit?.ResponseData?.TranslatedText ?? "";
        }
    }
}