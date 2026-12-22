namespace Kafproperties.Application.PageSpeed
{
    public interface IPageSpeedClient
    {
        bool HasApiKey { get; }
        Task<PageSpeedReport> RunAsync(string url, string strategy, CancellationToken ct);
    }

    public sealed class PageSpeedException(string message, int statusCode = 502) : Exception(message)
    {
        public int StatusCode { get; } = statusCode;
    }
}
