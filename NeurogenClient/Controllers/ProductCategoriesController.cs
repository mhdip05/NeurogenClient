using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NeurogenClient.Models;

namespace NeurogenClient.Controllers
{
    public class ProductCategoriesController : Controller
    {
        // GET: ProductCategories
        public ActionResult Index()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];

            string ConName = "ProductCategories";
            string ActionName = "index";
//            if ((roleid == null || roleid == string.Empty) && (userid == null || userid == string.Empty) && (companyId == null || companyId == string.Empty))
//            {
//                Response.Redirect("/Login/Index");
//            }
//            bool permission = CoreRules.UserPermission(roleid, userid, ConName, ActionName);
//            if (!permission)
//               Response.Redirect("/Error/Index");

            return View();
        } 
        public ActionResult AllGeneralProducts()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];

            string ConName = "ProductCategories";
            string ActionName = "AllGeneralProducts";
//            if ((roleid == null || roleid == string.Empty) && (userid == null || userid == string.Empty) && (companyId == null || companyId == string.Empty))
//            {
//                Response.Redirect("/Login/Index");
//            }
//            bool permission = CoreRules.UserPermission(roleid, userid, ConName, ActionName);
//            if (!permission)
//               Response.Redirect("/Error/Index");

            return View();
        }

        public ActionResult ProductCategoryBranchMapping()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];

            string ConName = "ProductCategories";
            string ActionName = "ProductCategoryBranchMapping";
//            if ((roleid == null || roleid == string.Empty) && (userid == null || userid == string.Empty) && (companyId == null || companyId == string.Empty))
//            {
//                Response.Redirect("/Login/Index");
//            }

            return View();
        }

    }
}