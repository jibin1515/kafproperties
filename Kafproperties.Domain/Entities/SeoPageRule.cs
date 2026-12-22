namespace Kafproperties.Domain.Entities
{
    public class SeoPageRule
    {
        public int Id { get; set; }
        public string Path { get; set; } = string.Empty;
        public bool NoIndex { get; set; }
        public bool ExcludeFromSitemap { get; set; }
        public string? CanonicalUrl { get; set; }
    }
}
