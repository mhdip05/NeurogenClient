
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NeurogenClient.Models;

namespace NeurogenClient.Controllers
{
    public class BrandController : Controller
    {
        //
        // GET: /Brand/
        public ActionResult Index()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            string ConName = "Brand";
            string ActionName = "Index";
            if (string.IsNullOrEmpty(roleid) && string.IsNullOrEmpty(userid) && string.IsNullOrEmpty(companyId))
            {
                Response.Redirect("/Login/Index");
            }
            bool permission = CoreRules.UserPermission(roleid, userid, ConName, ActionName);
//            if (!permission)
//                Response.Redirect("/Error/Index");
            ViewBag.companyId = companyId;
            return View();
        }
	}
}