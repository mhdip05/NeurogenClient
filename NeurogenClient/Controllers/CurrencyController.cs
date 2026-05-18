using System.Web.Mvc;
using NeurogenClient.Models;

namespace NeurogenClient.Controllers
{
    public class CurrencyController : Controller
    {
        // GET: Unit
        public ActionResult Index()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];

            string ConName = "Currency";
            string ActionName = "index";
            if (string.IsNullOrEmpty(roleid) && string.IsNullOrEmpty(userid) && string.IsNullOrEmpty(companyId))
            {
                Response.Redirect("/Login/Index");
            }
//            bool permission = CoreRules.UserPermission(roleid, userid, ConName, ActionName);
//            if (!permission)
//                Response.Redirect("/Error/Index");

            return View();
        }
    }
}