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

        // POST: /api/summarize/buffered
        [HttpPost("buffered")]
        public async Task<IActionResult> GetSummary(IFormFile document, CancellationToken cancellationToken)
        {
            using MemoryStream file = new();

            await document.CopyToAsync(file, cancellationToken);

            // Reset stream position before reading it
            
            file.Position = 0;

            var ext = Path.GetExtension(document.FileName);

            var result = await _summarizer.SummarizeAsync(file, ext, cancellationToken);

            return Ok(result);
        }

        // Post: /api/summarize/stream
        [HttpPost("stream")]
        public IAsyncEnumerable<string> GetSummaryStream(IFormFile document, CancellationToken cancellationToken)
        {
            var file = new MemoryStream();

            // Synchronous copy because iterator methods cannot easily await before yielding
            document.CopyTo(file);

            file.Position = 0;

            var ext = Path.GetExtension(document.FileName);
            return _summarizer.SummarizeStreamAsync(file, ext, cancellationToken);

        }
    }
}
