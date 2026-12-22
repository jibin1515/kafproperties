namespace Kafproperties.Application.DTOs.Seo
{
    public sealed class SeoRow
    {
        public const int TitleMin = 20;
        public const int TitleMax = 60;
        public const int DescriptionMin = 70;
        public const int DescriptionMax = 160;

        public string Type { get; init; } = string.Empty;
        public long Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Path { get; init; } = string.Empty;
        public bool Active { get; init; } = true;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DefaultTitle { get; init; } = string.Empty;
        public string DefaultDescription { get; init; } = string.Empty;

        public bool DuplicateTitle { get; set; }

        public string EffectiveTitle => Pick(Title, DefaultTitle);
        public string EffectiveDescription => Pick(Description, DefaultDescription);

        public bool UsesOnlyDefaults => string.IsNullOrWhiteSpace(Title) && string.IsNullOrWhiteSpace(Description);

        public List<string> Issues()
        {
            var issues = new List<string>();
            Check(issues, "Title", EffectiveTitle, TitleMin, TitleMax);
            Check(issues, "Description", EffectiveDescription, DescriptionMin, DescriptionMax);
            if (DuplicateTitle)
            {
                issues.Add("Title is the same as another page");
            }
            return issues;
        }

        public string Status()
        {
            if (Issues().Count > 0) return "check";
            return UsesOnlyDefaults ? "default" : "good";
        }

        private static void Check(List<string> issues, string label, string text, int min, int max)
        {
            var length = text.Trim().Length;
            if (length == 0) issues.Add($"{label} is empty");
            else if (length > max) issues.Add($"{label} is too long ({length} of {max}); search results will cut it");
            else if (length < min) issues.Add($"{label} is very short ({length}; aim for {min}-{max})");
        }

        private static string Pick(string saved, string fallback) =>
            string.IsNullOrWhiteSpace(saved) ? fallback : saved.Trim();
    }

    public sealed record SeoGroup(string Type, string Label, string Hint, List<SeoRow> Rows);

    public sealed class SeoSaveRequest
    {
        public string Type { get; set; } = string.Empty;
        public long Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
    }
}
