namespace Kafproperties.Application.Common
{
    public static class HomepageSections
    {
        public const string Banner = "Banner";
        public const string Intro = "Intro";
        public const string Services = "Services";
        public const string Properties = "Properties";
        public const string News = "News";
        public const string Contact = "Contact";

        public static readonly IReadOnlyList<(string Key, string Name, int Order)> All =
        [
            (Banner, "Hero Banner Slider", 1),
            (Intro, "Company Intro Section", 2),
            (Services, "Our Services Section", 3),
            (Properties, "Our Properties Section", 4),
            (News, "News & Updates Section", 5),
            (Contact, "Feedback & Map Section", 6)
        ];

        public static bool TryGetMetadata(string key, out (string Key, string Name, int Order) metadata)
        {
            foreach (var item in All)
            {
                if (string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase))
                {
                    metadata = item;
                    return true;
                }
            }

            metadata = default;
            return false;
        }
    }
}
