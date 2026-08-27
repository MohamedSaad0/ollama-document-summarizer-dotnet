using Summarize.IO.DTOs;
using Summarize.IO.Interfaces;
using Summarize.IO.Models;

namespace Summarize.IO.Services
{
    public class SummarizerService :ISummarizer
    {
        private readonly HttpClient _httpClient;

        public SummarizerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<Summary> Summarize(Stream fileStream, CancellationToken cancellationToken)
        {
            // Reading the text from the uploaded file stream
            using var reader = new StreamReader(fileStream);
            var documentText = await reader.ReadToEndAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(documentText))
            {
                return new Summary { Content = "The Document was empty." };
            }


            // Prepare the request DTO
            OllamaGenerateRequest requestPayload = new OllamaGenerateRequest
            {
                Model = "gemma4:31b-cloud",
                Prompt = $"Summarize this document clearly and concisely: \n\n{documentText}",
                Stream = false
            };

            // Sending the request to Ollama
            var response = await _httpClient.PostAsJsonAsync("/api/generate", requestPayload, cancellationToken);
                response.EnsureSuccessStatusCode();

            // Deserializing the Json resp into the DTO
            var result = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(cancellationToken: cancellationToken);

            //var rawJson = await response.Content.ReadAsStringAsync(cancellationToken);

            //var result = System.Text.Json.JsonSerializer.Deserialize<OllamaGenerateResponse>(rawJson);

            return new Summary()
            {
                Content = result?.Response ?? "No summary generated."
            };
        }

    }
}
