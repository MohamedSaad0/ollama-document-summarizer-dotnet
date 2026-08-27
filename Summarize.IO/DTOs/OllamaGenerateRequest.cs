using System.Text.Json.Serialization;

namespace Summarize.IO.DTOs
{
    public class OllamaGenerateRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("prompt")]
        public string Prompt { get; set; }  = string.Empty;

        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = false;
    }
}
