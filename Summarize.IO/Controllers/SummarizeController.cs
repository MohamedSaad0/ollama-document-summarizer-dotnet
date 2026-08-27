using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Summarize.IO.Interfaces;

namespace Summarize.IO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SummarizeController : ControllerBase
    {
        private readonly ISummarizer _summarizer;

        // Injecting the interface similar to laravel
        public SummarizeController(ISummarizer summarizer)
        {
            _summarizer = summarizer;
        }

        [HttpPost]
        public async Task<IActionResult> GetSummary(IFormFile document, CancellationToken cancellationToken)
        {
          using MemoryStream file = new();

            await document.CopyToAsync(file, cancellationToken);

            // Reset stream position before reading it

            file.Position = 0;

            var result = await _summarizer.Summarize(file, document.FileName, cancellationToken);

            return Ok(result);
        }
    }
}
