using System.Text.Json.Serialization;

namespace Kafproperties.Web.Analytics
{
    public sealed class CollectPayload
    {
        [JsonPropertyName("t")] public string? Type { get; set; }
        [JsonPropertyName("pv")] public string? PageViewId { get; set; }
        [JsonPropertyName("p")] public string? Path { get; set; }
        [JsonPropertyName("ti")] public string? Title { get; set; }
        [JsonPropertyName("r")] public string? Referrer { get; set; }
        [JsonPropertyName("q")] public string? Query { get; set; }
        [JsonPropertyName("l")] public string? Language { get; set; }
        [JsonPropertyName("sl")] public string? SiteLanguage { get; set; }
        [JsonPropertyName("sw")] public int? ScreenWidth { get; set; }
        [JsonPropertyName("sh")] public int? ScreenHeight { get; set; }
        [JsonPropertyName("tp")] public int? TouchPoints { get; set; }
        [JsonPropertyName("wd")] public bool? Webdriver { get; set; }
        [JsonPropertyName("pl")] public int? Plugins { get; set; }
        [JsonPropertyName("ln")] public int? Languages { get; set; }
        [JsonPropertyName("lv")] public string? LegacyVisitorId { get; set; }
        [JsonPropertyName("d")] public int? EngagedSeconds { get; set; }
        [JsonPropertyName("sc")] public int? ScrollPercent { get; set; }
        [JsonPropertyName("k")] public string? EventType { get; set; }
        [JsonPropertyName("lb")] public string? Label { get; set; }
    }
}
