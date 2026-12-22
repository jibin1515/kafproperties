namespace Kafproperties.Domain.Entities
{
    public class SeoSetting
    {
        public int Id { get; set; }
        public string SettingKey { get; set; } = string.Empty;
        public string? SettingValue { get; set; }
    }
}
