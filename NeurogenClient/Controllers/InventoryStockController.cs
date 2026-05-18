using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NeurogenClient.Controllers
{
    public class InventoryStockController : Controller
    {
        //
        // GET: /InventoryStock/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult UOMConversion()
        {
            return View();
        }


	}
}

