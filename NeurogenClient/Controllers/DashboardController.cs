using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NeurogenClient.Controllers
{
    public class DashboardController : Controller
    {
        // GET: Deshboad
       
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Analytics()
        {
            return View();
        }
    }
}