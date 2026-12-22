namespace Kafproperties.Application.PageSpeed
{
    public sealed class PageSpeedReport
    {
        public string Strategy { get; init; } = string.Empty;
        public string RequestedUrl { get; init; } = string.Empty;
        public string FinalUrl { get; init; } = string.Empty;
        public string? FetchedAt { get; init; }
        public string? LighthouseVersion { get; init; }
        public PageSpeedEnvironment Environment { get; init; } = new();
        public List<string> RunWarnings { get; init; } = [];
        public List<PageSpeedCategory> Categories { get; init; } = [];
        public List<PageSpeedGroup> Groups { get; init; } = [];
        public List<PageSpeedAudit> Audits { get; init; } = [];
        public PageSpeedField? PageField { get; init; }
        public PageSpeedField? OriginField { get; init; }
        public string? Screenshot { get; init; }
    }

    public sealed class PageSpeedEnvironment
    {
        public string? UserAgent { get; init; }
        public string? FormFactor { get; init; }
        public string? ThrottlingMethod { get; init; }
        public double? RttMs { get; init; }
        public double? ThroughputKbps { get; init; }
        public double? CpuSlowdown { get; init; }
        public double? BenchmarkIndex { get; init; }
        public double? TotalMs { get; init; }
    }

    public sealed class PageSpeedCategory
    {
        public string Id { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public int? Score { get; init; }
    }

    public sealed class PageSpeedGroup
    {
        public string Id { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
    }

    public sealed class PageSpeedAudit
    {
        public string Id { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
        public string Category { get; init; } = string.Empty;
        public string? Group { get; init; }
        public double Weight { get; init; }
        public string? Acronym { get; init; }
        public double? Score { get; init; }
        public string Status { get; init; } = "info";
        public string? DisplayValue { get; init; }
        public double? NumericValue { get; init; }
        public string? NumericUnit { get; init; }
        public double? SavingsMs { get; init; }
        public double? SavingsBytes { get; init; }
        public string? Note { get; init; }
        public List<string> Warnings { get; init; } = [];
        public List<PageSpeedTable> Tables { get; init; } = [];
    }

    public sealed class PageSpeedTable
    {
        public List<string> Headings { get; init; } = [];
        public List<List<string>> Rows { get; init; } = [];
        public int TotalRows { get; init; }
    }

    public sealed class PageSpeedField
    {
        public string? Id { get; init; }
        public string? OverallCategory { get; init; }
        public bool OriginFallback { get; init; }
        public List<PageSpeedFieldMetric> Metrics { get; init; } = [];
    }

    public sealed class PageSpeedFieldMetric
    {
        public string Key { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public double Value { get; init; }
        public string Display { get; init; } = string.Empty;
        public string? Category { get; init; }
        public double Good { get; init; }
        public double NeedsImprovement { get; init; }
        public double Poor { get; init; }
    }
}
