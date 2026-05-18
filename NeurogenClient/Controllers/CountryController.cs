using System.Web.Mvc;
using NeurogenClient.Models;

namespace NeurogenClient.Controllers
{
    public class CountryController : Controller
    {
        //
        // GET: /Country/
        public ActionResult Index()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];

            string ConName = "Country";
            string ActionName = "Index";

            if (string.IsNullOrEmpty(roleid) && string.IsNullOrEmpty(userid))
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