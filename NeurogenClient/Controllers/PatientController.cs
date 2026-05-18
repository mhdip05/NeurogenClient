using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NeurogenClient.Controllers
{
    public class PatientController : Controller
    {
        // GET: Patient
        public ActionResult Index()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }
        public ActionResult Add()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }

        public ActionResult Addnew()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }


       
        public ActionResult Edit(int patientId, int appointmentId=0)
        {
            ViewBag.patientId = patientId;
            ViewBag.appointmentId = appointmentId;
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }
        public ActionResult PresscriptionList()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }

        public ActionResult PatientInfo(int patientId)
        {
            ViewBag.patientId = patientId;
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }
    }
}