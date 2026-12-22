using System.Text.Json;

namespace Kafproperties.Web.Helpers
{
    public class RecaptchaService
    {
        private readonly HttpClient _httpClient;
        private readonly string _siteKey;
        private readonly string _secretKey;

        public RecaptchaService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _siteKey = (configuration["Recaptcha:SiteKey"] ?? string.Empty).Trim();
            _secretKey = (configuration["Recaptcha:SecretKey"] ?? string.Empty).Trim();
        }

        public string SiteKey => _siteKey;
        public bool IsEnabled => !string.IsNullOrWhiteSpace(_siteKey) && !string.IsNullOrWhiteSpace(_secretKey);

        public async Task<bool> VerifyAsync(string? token, string? remoteIp, CancellationToken cancellationToken = default)
        {
            // When keys are not configured yet (e.g. local development before hosting), skip verification.
            if (!IsEnabled)
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            var fields = new Dictionary<string, string>
            {
                ["secret"] = _secretKey,
                ["response"] = token.Trim()
            };
            if (!string.IsNullOrWhiteSpace(remoteIp))
            {
                fields["remoteip"] = remoteIp;
            }

            using var content = new FormUrlEncodedContent(fields);
            using var response = await _httpClient.PostAsync("https://www.google.com/recaptcha/api/siteverify", content, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("success", out var successProp) && successProp.GetBoolean();
        }
    }
}
