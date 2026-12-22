namespace Kafproperties.Domain.Entities
{
    public class SocialSetting
    {
        public const string OgDefaultImage = "social.og_default_image";
        public const string OgSiteName = "social.og_site_name";
        public const string TwitterHandle = "social.twitter_handle";
        public const string FacebookAppId = "social.facebook_app_id";
        public const string FacebookAppSecret = "social.facebook_app_secret";

        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string? Value { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
