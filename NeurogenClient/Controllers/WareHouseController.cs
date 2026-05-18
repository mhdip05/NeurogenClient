using System.Web.Mvc;

namespace NeurogenClient.Controllers
{
    public class WareHouseController : Controller
    {
        //
        // GET: /SetupClient/WareHouse/
        public ActionResult Add()
        {
            ViewBag.warehouse_id = "0";
            if (Request.QueryString["warehouse_id"] != null)
            {
                ViewBag.warehouse_id = Request.QueryString["warehouse_id"];
            }
            return View();
        }

        public ActionResult Index()
        {
            return View();
        }

        //public ActionResult Edit(int warehouse_id)
        //{
        //    ViewBag.warehouse_id = warehouse_id;
        //    return View();
        //}
	}
}