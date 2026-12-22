namespace Kafproperties.Domain.Entities
{
    public class SeoSocial
    {
        public int Id { get; set; }
        public string Path { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        public string? Url { get; set; }
        public int? ImageWidth { get; set; }
        public int? ImageHeight { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
