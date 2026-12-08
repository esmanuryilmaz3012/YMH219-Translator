using System.Net.Http;
using System.Threading.Tasks;

namespace YMH219_Translator.Services
{
    public class CeviriServisi
    {
        private static readonly HttpClient _istemci = new HttpClient();

        public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            // Henüz boş. Adım adım dolduracağız.
            throw new NotImplementedException();
        }
    }
}