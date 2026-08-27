using Summarize.IO.Models;

namespace Summarize.IO.Interfaces
{
    public interface ISummarizer
    {
        public Task<Summary> Summarize(Stream stream, string fileName, CancellationToken cancellationToken);
    }
}
