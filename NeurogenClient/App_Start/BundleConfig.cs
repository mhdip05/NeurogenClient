using System.Web;
using System.Web.Optimization;

namespace NeurogenClient
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {


            bundles.Add(new StyleBundle("~/Content/kendo/styles/css").Include(
                  "~/Content/kendo/styles/kendo.common-bootstrap.min.css",
                  "~/Content/kendo/styles/kendo.bootstrap.min.css")); 
            
            bundles.Add(new StyleBundle("~/Content/kendo/styles/css/nova").Include(
                  "~/Content/kendo/styles/kendo.common-nova.min.css",
                  "~/Content/kendo/styles/kendo.nova.min.css"));

            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-3.5.1.min.js"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new ScriptBundle("~/Content/dateRange").Include(
                      "~/Content/Date_Range_Picker/moment.min.js",
                       "~/Content/Date_Range_Picker/daterangepicker.js"));
       
            bundles.Add(new ScriptBundle("~/bundles/bower/plugin").Include(
                      "~/Content/AdminLTE/bower_components/fastclick/lib/fastclick.js",
                      "~/Content/AdminLTE/bower_components/query-sparkline/dist/jquery.sparkline.min.js",
                      "~/Content/AdminLTE/bower_components/jquery-slimscroll/jquery.slimscroll.min.js",
                      "~/Content/AdminLTE/bower_components/chart.js/Chart.js"
                      ));

            bundles.Add(new ScriptBundle("~/bundles/kendo/js").Include(
                      "~/Content/kendo/js/kendo.all.min.js"));

            bundles.Add(new ScriptBundle("~/bundles/AdminLTE/dist/js").Include(
                 "~/Content/AdminLTE/dist/js/adminlte.min.js",
                 "~/Content/AdminLTE/dist/js/demo.js"));

            bundles.IgnoreList.Clear();

            BundleTable.EnableOptimizations = true;
        }
    }
}
