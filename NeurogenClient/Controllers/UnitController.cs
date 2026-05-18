using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NeurogenClient.Controllers
{
    public class UnitController : Controller
    {
        //
        // GET: /Unit/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Edit(int unit_id)
        {
            ViewBag.unit_id = unit_id;
            return View();
        }
	}
}