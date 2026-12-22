using System.Net;
using System.Text;
using System.Text.Json;
using Kafproperties.Application.PageSpeed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kafproperties.Infrastructure.PageSpeed
{
    public sealed class PageSpeedClient(HttpClient http, IOptions<PageSpeedOptions> options, ILogger<PageSpeedClient> log) : IPageSpeedClient
    {
        private const string Endpoint = "https://www.googleapis.com/pagespeedonline/v5/runPagespeed";

        public bool HasApiKey => !string.IsNullOrWhiteSpace(options.Value.ApiKey);

        public async Task<PageSpeedReport> RunAsync(string url, string strategy, CancellationToken ct)
        {
            var query = new StringBuilder(Endpoint)
                .Append("?url=").Append(Uri.EscapeDataString(url))
                .Append("&strategy=").Append(strategy.ToUpperInvariant())
                .Append("&category=PERFORMANCE&category=ACCESSIBILITY&category=BEST_PRACTICES&category=SEO")
                .Append("&locale=en");

            if (HasApiKey)
            {
                query.Append("&key=").Append(Uri.EscapeDataString(options.Value.ApiKey.Trim()));
            }

            try
            {
                using var response = await http.GetAsync(query.ToString(), HttpCompletionOption.ResponseHeadersRead, ct);
                if (!response.IsSuccessStatusCode) throw await FailureAsync(response, ct);

                await using var body = await response.Content.ReadAsStreamAsync(ct);
                using var doc = await JsonDocument.ParseAsync(body, cancellationToken: ct);
                return PageSpeedReportMapper.Map(doc.RootElement, strategy);
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                throw new PageSpeedException($"Google did not answer within {options.Value.TimeoutSeconds} seconds. Try again in a minute.", 504);
            }
            catch (HttpRequestException ex)
            {
                log.LogWarning(ex, "Could not reach the PageSpeed Insights API.");
                throw new PageSpeedException("This server could not reach Google (www.googleapis.com). Check that outgoing HTTPS requests are allowed.");
            }
            catch (JsonException ex)
            {
                log.LogWarning(ex, "The PageSpeed Insights API returned invalid JSON.");
                throw new PageSpeedException("Google sent a reply that could not be read. Try again.");
            }
        }

        private async Task<PageSpeedException> FailureAsync(HttpResponseMessage response, CancellationToken ct)
        {
            string? googleMessage = null;
            try
            {
                await using var body = await response.Content.ReadAsStreamAsync(ct);
                using var doc = await JsonDocument.ParseAsync(body, cancellationToken: ct);
                if (doc.RootElement.TryGetProperty("error", out var error) &&
                    error.TryGetProperty("message", out var m) &&
                    m.ValueKind == JsonValueKind.String)
                {
                    googleMessage = m.GetString();
                }
            }
            catch (JsonException) { }

            if (googleMessage is { Length: > 300 }) googleMessage = googleMessage[..300] + "…";
            var status = response.StatusCode;
            log.LogWarning("PageSpeed Insights API answered {Status}: {Message}", (int)status, googleMessage);

            if (googleMessage is not null && googleMessage.Contains("API key", StringComparison.OrdinalIgnoreCase))
                return new PageSpeedException("Google does not accept the PageSpeed API key. " + googleMessage, 502);

            return status switch
            {
                HttpStatusCode.TooManyRequests => new PageSpeedException(HasApiKey
                    ? "Google's PageSpeed limit has been reached for now. Wait a few minutes and try again."
                    : "Google's free shared PageSpeed quota is used up. Add a PageSpeed:ApiKey in configuration.", 429),
                HttpStatusCode.Forbidden => new PageSpeedException("Google refused the request. Ensure PageSpeed Insights API is enabled. " + googleMessage, 502),
                HttpStatusCode.BadRequest => new PageSpeedException("Google could not test this page: " + (googleMessage ?? "bad request"), 400),
                >= HttpStatusCode.InternalServerError => new PageSpeedException("Google's PageSpeed service had a problem. Try again in a minute.", 502),
                _ => new PageSpeedException($"Google answered with HTTP {(int)status}. " + googleMessage, 502)
            };
        }
    }
}
