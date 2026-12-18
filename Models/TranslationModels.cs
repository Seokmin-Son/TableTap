using System.Text.Json.Serialization;

namespace TableTap.Models
{
    public class TranslateRequest
    {
        [JsonPropertyName("texts")] public List<string>? Texts { get; set; }
    }
}
