namespace Kafproperties.Application.Common
{
    public static class StandardPages
    {
        public const string HomeSlug = "index";

        public sealed record StandardPageDefinition(
            string Slug,
            string Name,
            string BannerTitle,
            string BannerTitleAr,
            string DefaultSeoTitle,
            string DefaultSeoTitleAr,
            string DefaultSeoDescription,
            string DefaultSeoDescriptionAr,
            bool IsPermanent = false);

        public static readonly IReadOnlyList<StandardPageDefinition> Definitions =
        [
            new(
                HomeSlug,
                "Home",
                "Home",
                "الرئيسية",
                "KAF Properties | Global Real Estate Development & Investment",
                "كاف العقارية | التطوير العقاري والاستثمار العالمي",
                "KAF Properties specializes in the development and management of residential, commercial, and investment real estate portfolios across Kuwait, MENA, Europe, and the US.",
                "تتخصص كاف العقارية في تطوير وإدارة المحافظ العقارية السكنية والتجارية والاستثمارية في الكويت ومنطقة الشرق الأوسط وأوروبا والولايات المتحدة.",
                IsPermanent: true),
            new(
                "about",
                "Company Overview",
                "About KAF",
                "عن كاف العقارية",
                "Company Overview | KAF Properties",
                "نبذة عن الشركة | كاف العقارية",
                "Learn about KAF Properties, our regional and international presence, and our commitment to quality real estate development and investment management.",
                "تعرف على كاف العقارية وحضورنا الإقليمي والدولي والتزامنا بالتميز في التطوير العقاري وإدارة الاستثمارات."),
            new(
                "vision-mission",
                "Vision Mission Values",
                "Vision Mission Values",
                "الرؤية والرسالة والقيم",
                "Vision, Mission & Values | KAF Properties",
                "الرؤية والرسالة والقيم | كاف العقارية",
                "Discover the vision, mission, and core corporate values driving KAF Properties forward across local and global real estate markets.",
                "اكتشف رؤية ورسالة وقيم كاف العقارية الأساسية في الأسواق العقارية المحلية والعالمية."),
            new(
                "board-directors",
                "Board of Directors",
                "Board of Directors",
                "مجلس الإدارة",
                "Board of Directors | KAF Properties",
                "مجلس الإدارة | كاف العقارية",
                "Meet the Board of Directors guiding corporate governance, transparency, and long-term growth at KAF Properties.",
                "تعرّف على مجلس إدارة كاف العقارية وقيادتنا الاستراتيجية وحوكمة الشركة."),
            new(
                "services",
                "Services",
                "Services",
                "خدماتنا",
                "Real Estate Services | KAF Properties",
                "خدماتنا العقارية | كاف العقارية",
                "Comprehensive real estate solutions including development, property management, investment solutions, project execution, and strategic partnerships.",
                "حلول عقارية شاملة تشمل التطوير العقاري، إدارة العقارات، الحلول الاستثمارية، تنفيذ المشاريع والشراكات."),
            new(
                "properties",
                "Our Properties",
                "Our Properties",
                "عقاراتنا",
                "Our Properties | KAF Properties",
                "عقاراتنا | كاف العقارية",
                "Explore our portfolio of residential, commercial, and investment properties across Kuwait, MENA, Europe, and the US.",
                "استعرض محفظتنا من العقارات السكنية والتجارية والاستثمارية في الكويت والشرق الأوسط وأوروبا والولايات المتحدة."),
            new(
                "news",
                "News & Updates",
                "News & Updates",
                "الأخبار والمستجدات",
                "News & Updates | KAF Properties",
                "الأخبار والمستجدات | كاف العقارية",
                "Stay informed with the latest corporate announcements, project updates, and milestones from KAF Properties.",
                "ابقَ على اطلاع بأحدث الأخبار والمستجدات وإنجازات المشاريع في كاف العقارية."),
            new(
                "insights-articles",
                "Insights & Articles",
                "Insights & Articles",
                "رؤى ومقالات",
                "Insights & Articles | KAF Properties",
                "رؤى ومقالات | كاف العقارية",
                "Read expert perspectives, market analysis, and real estate investment insights from the KAF Properties team.",
                "اطلع على تحليلات السوق والرؤى العقارية والاستثمارية من فريق كاف العقارية."),
            new(
                "contact",
                "Contact Us",
                "Contact Us",
                "اتصل بنا",
                "Contact Us | KAF Properties",
                "اتصل بنا | كاف العقارية",
                "Get in touch with KAF Properties in Kuwait for real estate development, investment inquiries, and partnerships.",
                "تواصل مع كاف العقارية في الكويت للاستفسارات العقارية والشراكات الاستثمارية.")
        ];

        public static string NormalizeSlug(string? slug) =>
            (slug ?? string.Empty).Trim().Trim('/').ToLowerInvariant();

        public static bool IsHomeSlug(string? slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return false;
            }

            var trimmed = slug.Trim();
            return trimmed == "/" || string.Equals(NormalizeSlug(trimmed), HomeSlug, StringComparison.OrdinalIgnoreCase);
        }

        public static StandardPageDefinition? FindBySlug(string? slug)
        {
            var normalized = IsHomeSlug(slug) ? HomeSlug : NormalizeSlug(slug);
            return Definitions.FirstOrDefault(x => string.Equals(x.Slug, normalized, StringComparison.OrdinalIgnoreCase));
        }

        public static string GetPublicUrl(string? slug)
        {
            var normalized = NormalizeSlug(slug);
            return string.IsNullOrEmpty(normalized) || normalized == HomeSlug ? "/" : $"/{normalized}";
        }
    }
}
