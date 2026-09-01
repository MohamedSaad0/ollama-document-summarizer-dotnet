using DocumentFormat.OpenXml.Packaging;
using Summarize.IO.DTOs;
using Summarize.IO.Interfaces;
using Summarize.IO.Models;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace Summarize.IO.Services
{
    public class SummarizerService : ISummarizer
    {
        private readonly HttpClient _httpClient;

        public SummarizerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Summary> SummarizeAsync(Stream fileStream, string ext, CancellationToken cancellationToken)
        {

            var documentText = await ExtractTextAsync(fileStream, ext, cancellationToken);


            if (string.IsNullOrEmpty(documentText))
            {
                return new Summary { Content = "The Document was empty." };
            }


            // Prepare the request DTO
            var requestPayload = new OllamaGenerateRequest
            {
                Model = "gemma4:31b-cloud",
                Prompt = $"Summarize this document clearly and concisely: \n\n{documentText}",
                Stream = false
            };

            var response = await _httpClient.PostAsJsonAsync("/api/generate", requestPayload, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(cancellationToken);

            // Deserializing the Json res into the DTO
            return new Summary()
            {
                Content = result?.Response ?? "No summary generated."
            };
        }



        private static string ExtractTextFromPdf(Stream fileStream)
        {
            //Openeing the pdf file
            using var pdfDocument = PdfDocument.Open(fileStream);

            // Using StringBuilder to combine the text from multiple pages
            // The string builder can be neglected however when using += in a loop it will create a new string in memory every single time
            var textBuilder = new StringBuilder();

            // Looping through all the pages
            foreach (var page in pdfDocument.GetPages())
            {
                // the ContentOrderTextExtractor attempts to read the text om a human-readable order
                var text = ContentOrderTextExtractor.GetText(page);
                textBuilder.Append(text);
            }

            return textBuilder.ToString();

        }

        private static string ExtractTextFromDocx(Stream fileStream)
        {
            // Opening the doc in read-only mode
            using var wordDocument = WordprocessingDocument.Open(fileStream, false);

            var body = wordDocument.MainDocumentPart?.Document?.Body;

            return body?.InnerText ?? string.Empty;
        }

        private static async Task<string> ExtractTextAsync(Stream fileStream, string ext, CancellationToken cancellationToken)
        {
            if (ext.Equals(".docx", StringComparison.OrdinalIgnoreCase))
            {
                return ExtractTextFromDocx(fileStream);

            }
            else if (ext.Equals(".txt", StringComparison.OrdinalIgnoreCase))
            {
                using var reader = new StreamReader(fileStream);
                return await reader.ReadToEndAsync(cancellationToken);
                // Reset stream position before reading it

            }
            else if (ext.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return ExtractTextFromPdf(fileStream);
            }

            return string.Empty;
        }
        public async IAsyncEnumerable<string> SummarizeStreamAsync(Stream fileStream, string ext, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var documentText = await ExtractTextAsync(fileStream, ext, cancellationToken);

            if (string.IsNullOrEmpty(documentText))
            {
                yield return "The document was empty.";
                yield break;

            }

            var requestPaylod = new OllamaGenerateRequest
            {
                Model = "gemma4:31b-cloud",
                Prompt = $"Summarize this document clearly and concisely: \n\n{documentText}",
                Stream = true
            };

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/api/generate")
            {
                Content = JsonContent.Create(requestPaylod)
            };

            using var response = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var streamReader = new StreamReader(responseStream);

            string? line;

            while ((line = await streamReader.ReadLineAsync(cancellationToken)) != null && !cancellationToken.IsCancellationRequested)
            {
                line = await streamReader.ReadLineAsync(cancellationToken);
                if (string.IsNullOrEmpty(line)) continue;

                var chunk = JsonSerializer.Deserialize<OllamaGenerateResponse>(line);
                if (chunk != null)
                {
                    yield return chunk.Response;
                    if (chunk.Done) yield break;
                }
            }


        }
    }
}
