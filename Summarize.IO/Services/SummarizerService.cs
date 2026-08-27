using DocumentFormat.OpenXml.Packaging;
using Summarize.IO.DTOs;
using Summarize.IO.Interfaces;
using Summarize.IO.Models;
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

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
            }else if(fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                documentText = ExtractTextFromPdf(fileStream);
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

            return new Summary()
            {
                Content = result?.Response ?? "No summary generated."
            };
        }

        private string ExtractTextFromPdf(Stream fileStream)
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


            //Extract the body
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
