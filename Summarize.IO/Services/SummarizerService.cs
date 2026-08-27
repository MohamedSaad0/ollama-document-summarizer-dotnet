using Summarize.IO.DTOs;
using DocumentFormat.OpenXml.Packaging;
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

        public async Task<Summary> Summarize(Stream fileStream, string fileName ,CancellationToken cancellationToken)
        {

            string documentText = string.Empty;

            if (fileName.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
            {
                documentText = ExtractTextFromDocx(fileStream);
            }
            else if (fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                using var reader = new StreamReader(fileStream);
                documentText = await reader.ReadToEndAsync(cancellationToken);
            }
            else
            {
                return new Summary { Content = "Unsupported file format." };
            }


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

        private string ExtractTextFromDocx(Stream fileStream)
        {
            // Opening the doc in read-only mode
            using var wordDocument = WordprocessingDocument.Open(fileStream, false);

            var body = wordDocument.MainDocumentPart?.Document.Body;

            return body?.InnerText ?? string.Empty;
        }
    }
}
