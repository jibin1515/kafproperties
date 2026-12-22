namespace Kafproperties.Domain.Entities
{
    public class SeoRedirect
    {
        public int Id { get; set; }
        public string FromPath { get; set; } = string.Empty;
        public string ToUrl { get; set; } = string.Empty;
        public bool Permanent { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
