using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NeurogenClient.Controllers
{
    public class AttendancePolicyController : Controller
    {
        //
        // GET: /AttendancePolicy/
        public ActionResult Add()
        {
            return View();
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Edit(int attendance_policy_id)
        {
            ViewBag.attendance_policy_id = attendance_policy_id;
            return View();
        }
	}
}