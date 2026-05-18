using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using NeurogenClient.Models;
using Newtonsoft.Json;

namespace NeurogenClient.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            if (Session["user_name"] != null)
            {
                var url = "/Dashboard/Index";
                return Redirect(url);
            }
            return View();
        }

        public ActionResult RedrictToAdmin()
        {
            string employeeId = "";
            string customerId = "";
            string roleid = (string)Request.QueryString["role_id"];
            string userid = (string)Request.QueryString["user_id"];
            string username = (string)Request.QueryString["user_name"];
            string employee_email = (string)Request.QueryString["employee_email"];
            string employee_name = (string)Request.QueryString["employee_name"];
            string user_role_name = (string)Request.QueryString["emp_role_name"];
            string is_active = (string)Request.QueryString["is_active"];
            //string role_alias = (string)Request.QueryString["role_alias"];


            customerId = (string)Request.QueryString["customer_id"];
            employeeId = (string)Request.QueryString["employee_id"];
            string companyId = (string)Request.QueryString["company_id"];
            string branchId = (string)Request.QueryString["branch_id"];

       

            // user multiple role login check
            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "Deshboard/GetUserWiseRoleFromMappingTable?userId=" + userid;
            //string apidata = wbClient.DownloadString(downloadString);
            //List<UserMappingRole> oDeliAndDis = JsonConvert.DeserializeObject<List<UserMappingRole>>(apidata);
            string url = "";
            if (user_role_name.ToLower() == "doctor")
            {
                 url = "/Doctor/DoctorDashboard";
            }
            else
            {
                 url = "/Dashboard/Index";
            }
//            if (oDeliAndDis.Count == 0)
//            {
//                Session["user_role_id"] = roleid;
//                Session["user_role_name"] = user_role_name;
//                //Session["role_alias"] = role_alias;  
//                url = "/Deshboard/Index";
//            }
//            if (oDeliAndDis.Count == 1)
//            {
//                Session["user_role_id"] = roleid;
//                Session["user_role_name"] = user_role_name;
//                // Session["role_alias"] = role_alias; 
//                url = "/Deshboard/Index";
//            }
//            if (oDeliAndDis.Count > 1)
//            {
//                //ViewBag.list = oDeliAndDis;
//                url = "/Login/Chooserole";
//            }

         

            Session["user_role_id"] = roleid;
            Session["user_au_id"] = userid;
            Session["loginuser_name"] = username;  // changed by asma 20 Feb 2016...
            Session["company_id"] = companyId;
            Session["branch_id"] = branchId;  // Tanveer on 10.18.2017
  
            Session["employee_id"] = employeeId;
            Session["customer_id"] = customerId;
            Session["user_email"] = employee_email;
            Session["user_name"] = employee_name;
            Session["employee_name"] = employee_name;
            Session["user_role_name"] = user_role_name;

           
           


                return Redirect(url);
            

        }

        public ActionResult RedrictToLogin()
        {

            Session.Clear();
            Session.Abandon();
            return Redirect("/login/Index");
        }
        public ActionResult Chooserole()
        {
            return View();
        }

    }
}