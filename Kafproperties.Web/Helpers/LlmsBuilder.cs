using System.Text;
using Kafproperties.Application.DTOs.Seo;
using Kafproperties.Application.Helpers;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Web.Helpers
{
    public sealed class LlmsBuilder
    {
        private readonly PublicPageCatalog _catalog;
        private readonly KafpropertiesDbContext _db;
        private readonly SeoSettingsService _seo;

        public LlmsBuilder(PublicPageCatalog catalog, KafpropertiesDbContext db, SeoSettingsService seo)
        {
            _catalog = catalog;
            _db = db;
            _seo = seo;
        }

        public async Task<string> ServeAsync(bool full)
        {
            var saved = (await _seo.GetAsync()).Setting(full ? SeoKeys.LlmsFullText : SeoKeys.LlmsText);
            return string.IsNullOrWhiteSpace(saved) ? await GenerateAsync(full) : saved.Replace("\r\n", "\n");
        }

        public async Task<string> GenerateAsync(bool full)
        {
            var pages = await _catalog.GetListedAsync();
            var contactSetting = await _db.ContactSettings.AsNoTracking().FirstOrDefaultAsync();
            var sb = new StringBuilder();

            sb.AppendLine($"# {SeoDefaults.Brand}");
            sb.AppendLine();
            sb.AppendLine($"> {SeoDefaults.Brand} specializes in the development and management of residential, commercial, and investment real estate portfolios. Public site: https://{SeoDefaults.Host}");
            sb.AppendLine();

            if (contactSetting != null)
            {
                sb.AppendLine("## Corporate Contact");
                sb.AppendLine();
                Line(sb, "Address", contactSetting.Address ?? contactSetting.HomeAddress);
                Line(sb, "Phone", contactSetting.Phone1);
                Line(sb, "Email", contactSetting.Email1);
                sb.AppendLine();
            }

            foreach (var group in pages.GroupBy(p => p.Section))
            {
                sb.AppendLine("## " + group.Key);
                sb.AppendLine();
                foreach (var p in group)
                {
                    var desc = string.IsNullOrWhiteSpace(p.Description) ? string.Empty : ": " + Shorten(p.Description, full ? 400 : 160);
                    sb.AppendLine($"- [{p.Title}](https://{SeoDefaults.Host}{p.Path}){desc}");
                }
                sb.AppendLine();
            }

            return sb.ToString().TrimEnd() + "\n";
        }

        private static void Line(StringBuilder sb, string label, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                sb.AppendLine($"- **{label}**: {PublicPageCatalog.Clean(value)}");
        }

        private static string Shorten(string text, int max)
        {
            text = PublicPageCatalog.Clean(text);
            return text.Length <= max ? text : text[..(max - 1)] + "…";
        }
    }
}
