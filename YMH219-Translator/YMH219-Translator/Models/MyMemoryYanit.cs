using System.Text.Json.Serialization;

namespace YMH219_Translator.Models
{
    public class MyMemoryYanit
    {
        [JsonPropertyName("responseData")]
        public YanitVerisi? ResponseData { get; set; }

        [JsonPropertyName("responseStatus")]
        public int ResponseStatus { get; set; }

        [JsonPropertyName("quotaFinished")]
        public bool QuotaFinished { get; set; }
    }

    public class YanitVerisi
    {
        [JsonPropertyName("translatedText")]
        public string TranslatedText { get; set; } = "";
    }
}
