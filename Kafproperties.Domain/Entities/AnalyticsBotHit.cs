namespace Kafproperties.Domain.Entities
{
    public class AnalyticsBotHit
    {
        public int Id { get; set; }
        public DateTime Day { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Hits { get; set; }
        public string LastPath { get; set; } = "/";
        public DateTime LastSeen { get; set; }
    }
}
