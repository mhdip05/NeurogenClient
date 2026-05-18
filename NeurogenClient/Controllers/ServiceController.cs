using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Shared;
using Newtonsoft.Json;
//using HMSDevelopmentClient.Reports.crystal_models;

namespace HMSDevelopmentClient.Controllers
{
    public class ServiceController : Controller
    {
      
      
     
     
        public ActionResult ServiceAdd()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];

            //if (employee_id == null || employee_user_name == null || role_type_id == null)
            //{
            //    Response.Redirect("/Login/Index");
            //}
            //ViewBag.hospital_id = hospital_id;
            //ViewBag.employee_id = employee_id;

            return View();
        }
        public ActionResult SubServiceAdd()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];

            //if (employee_id == null || employee_user_name == null || role_type_id == null)
            //{
            //    Response.Redirect("/Login/Index");
            //}
            //ViewBag.hospital_id = hospital_id;
            //ViewBag.employee_id = employee_id;

            return View();
        }

        public ActionResult ServiceEmployeeMap()
        {
            //string employee_user_name = (string)Session["employee_user_name"];
            //string employee_id = (string)Session["employee_id"];
            //string role_type_id = (string)Session["role_type_id"];
            //string role_name = (string)Session["role_name"];
            //string employee_name = (string)Session["employee_name"];
            //string hospital_id = (string)Session["hospital_id"];

            //if (employee_id == null || employee_user_name == null || role_type_id == null)
            //{
            //    Response.Redirect("/Login/Index");
            //}
            //ViewBag.hospital_id = hospital_id;
            //ViewBag.employee_id = employee_id;
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];

            return View();
        }

    }
}