using System.Web;
using System.Web.Optimization;

namespace WebApplication5
{
    public class BundleConfig
    {
        // 如需統合的詳細資訊，請瀏覽 https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            // 預設bundles保持不變...
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new Bundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));

            // CSS Bundles
            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css",
                      "~/Content/custom.css")); // 合併到主要CSS bundle

            // OwlCarousel Bundles (修正路徑)
            bundles.Add(new StyleBundle("~/bundles/owl/css").Include(
                      "~/Content/owl.carousel.min.css"       // 直接根目錄
                      ));

            bundles.Add(new ScriptBundle("~/bundles/owl/js").Include(
                      "~/Scripts/owl.carousel.min.js"));      // 直接根目錄
        }

    }
}
