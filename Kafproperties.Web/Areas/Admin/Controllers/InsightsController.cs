using Kafproperties.Application.Interfaces;
using Kafproperties.Application.Services;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    public class InsightsController : NewsController
    {
        protected override string DefaultArticleType => "Insight";
        protected override string SectionDisplayTitle => "Insights & Articles";
        protected override string ViewFolder => "~/Areas/Admin/Views/Insights";
        protected override string UploadFolder => "insights";

        public InsightsController(INewsCatalogService newsCatalog, IFileStorageService storage)
            : base(newsCatalog, storage)
        {
        }
    }
}
