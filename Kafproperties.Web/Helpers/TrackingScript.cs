using System.Text;
using System.Text.RegularExpressions;
using Kafproperties.Application.DTOs.Seo;

namespace Kafproperties.Web.Helpers
{
    public static class TrackingScript
    {
        private static readonly Regex Ga4 = new(@"^G-[A-Z0-9]{4,20}$", RegexOptions.Compiled);
        private static readonly Regex Gtm = new(@"^GTM-[A-Z0-9]{4,12}$", RegexOptions.Compiled);
        private static readonly Regex Ads = new(@"^AW-[0-9]{6,14}$", RegexOptions.Compiled);
        private static readonly Regex Pixel = new(@"^[0-9]{8,20}$", RegexOptions.Compiled);
        private static readonly Regex Token = new(@"^[A-Za-z0-9_\-]{10,120}$", RegexOptions.Compiled);

        public static bool IsGa4(string? v) => v != null && Ga4.IsMatch(v.Trim());
        public static bool IsGtm(string? v) => v != null && Gtm.IsMatch(v.Trim());
        public static bool IsAds(string? v) => v != null && Ads.IsMatch(v.Trim());
        public static bool IsPixel(string? v) => v != null && Pixel.IsMatch(v.Trim());
        public static bool IsToken(string? v) => v != null && Token.IsMatch(v.Trim());

        private const string Events = """
            function ev(n,p){try{if(window.gtag){gtag('event',n,p);}else if(window.dataLayer){dataLayer.push(Object.assign({event:n},p));}
            if(window.fbq){var m={generate_lead:'Lead',click_to_call:'Contact',click_whatsapp:'Contact',click_email:'Contact'}[n];if(m)fbq('track',m);}}catch(e){}}
            document.addEventListener('click',function(e){var a=e.target.closest&&e.target.closest('a[href]');if(!a)return;var h=a.getAttribute('href')||'';
            if(/^tel:/i.test(h))ev('click_to_call',{link_url:h});else if(/^mailto:/i.test(h))ev('click_email',{link_url:h});
            else if(/(wa\.me|whatsapp\.com)/i.test(h))ev('click_whatsapp',{link_url:h});},true);
            """;

        public static string Build(SeoSnapshot s)
        {
            var ga4 = s.Setting(SeoKeys.Ga4).Trim();
            var gtm = s.Setting(SeoKeys.Gtm).Trim();
            var ads = s.Setting(SeoKeys.GoogleAds).Trim();
            var pixel = s.Setting(SeoKeys.MetaPixel).Trim();

            var js = new StringBuilder();
            if (IsGtm(gtm))
                js.Append("(function(w,d,s,l,i){w[l]=w[l]||[];w[l].push({'gtm.start':new Date().getTime(),event:'gtm.js'});var f=d.getElementsByTagName(s)[0],j=d.createElement(s);j.async=true;j.src='https://www.googletagmanager.com/gtm.js?id='+i;f.parentNode.insertBefore(j,f);})(window,document,'script','dataLayer','")
                  .Append(gtm).Append("');");

            var gtagIds = new[] { IsGa4(ga4) ? ga4 : null, IsAds(ads) ? ads : null }.Where(x => x != null).ToList();
            if (gtagIds.Count > 0)
            {
                js.Append("window.dataLayer=window.dataLayer||[];function gtag(){dataLayer.push(arguments);}gtag('js',new Date());");
                foreach (var id in gtagIds) js.Append("gtag('config','").Append(id).Append("');");
                js.Append("var g=document.createElement('script');g.async=true;g.src='https://www.googletagmanager.com/gtag/js?id=").Append(gtagIds[0]).Append("';document.head.appendChild(g);");
            }

            if (IsPixel(pixel))
                js.Append("!function(f,b,e,v,n,t,s){if(f.fbq)return;n=f.fbq=function(){n.callMethod?n.callMethod.apply(n,arguments):n.queue.push(arguments)};if(!f._fbq)f._fbq=n;n.push=n;n.loaded=!0;n.version='2.0';n.queue=[];t=b.createElement(e);t.async=!0;t.src=v;s=b.getElementsByTagName(e)[0];s.parentNode.insertBefore(t,s)}(window,document,'script','https://connect.facebook.net/en_US/fbevents.js');fbq('init','")
                  .Append(pixel).Append("');fbq('track','PageView');");

            if (js.Length > 0) js.Append(Events);
            return js.Length == 0 ? string.Empty : "addEventListener('load',function(){setTimeout(function(){" + js + "},300);});";
        }
    }
}
