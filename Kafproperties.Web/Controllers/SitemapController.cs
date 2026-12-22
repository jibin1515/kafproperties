using System.Text;
using System.Xml;
using Kafproperties.Application.DTOs.Seo;
using Kafproperties.Application.Helpers;
using Kafproperties.Web.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class SitemapController : Controller
    {
        private readonly PublicPageCatalog _catalog;
        private readonly SeoSettingsService _seo;

        public SitemapController(PublicPageCatalog catalog, SeoSettingsService seo)
        {
            _catalog = catalog;
            _seo = seo;
        }

        [HttpGet("/sitemap.xml")]
        public async Task<IActionResult> Index()
        {
            var pages = await _catalog.GetListedAsync();

            var extra = (await _seo.GetAsync()).Setting(SeoKeys.SitemapExtra)
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(l => l.StartsWith('/') && !l.StartsWith("//") && l.IndexOfAny([' ', '<', '>', '"']) < 0)
                .Select(l => l == "/" ? "/" : l.TrimEnd('/'))
                .Where(l => pages.All(p => !string.Equals(p.Path, l, StringComparison.OrdinalIgnoreCase)))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(l => new PublicPage("Extra", l, l, null, null));

            pages = pages.Concat(extra).ToList();

            var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true, OmitXmlDeclaration = false };
            using var memoryStream = new MemoryStream();
            using (var writer = XmlWriter.Create(memoryStream, settings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");

                foreach (var page in pages)
                {
                    var loc = "https://" + SeoDefaults.Host + (page.Path == "/" ? string.Empty : page.Path);
                    writer.WriteStartElement("url");
                    writer.WriteElementString("loc", loc);
                    if (page.Modified is { } modified && modified.Year > 2000)
                        writer.WriteElementString("lastmod", modified.ToString("yyyy-MM-dd"));
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }

            return Content(Encoding.UTF8.GetString(memoryStream.ToArray()), "application/xml; charset=utf-8", new UTF8Encoding(false));
        }
    }
}
