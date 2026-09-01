using Summarize.IO.Models;

namespace Summarize.IO.Interfaces
{
    public interface ISummarizer
    {
        Task<Summary> SummarizeAsync(Stream stream, string fileName, CancellationToken cancellationToken);

        IAsyncEnumerable<string> SummarizeStreamAsync(Stream stream, string fileName, CancellationToken cancellationToken);
    }
}
