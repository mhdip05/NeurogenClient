using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using NeurogenClient.Models;
//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Shared;
using Newtonsoft.Json;
using NeurogenClient.Reports.Crystal_Model;
//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Shared;
//using HMSDevelopmentClient.Reports.crystal_models;

namespace NeurogenClient.Controllers
{
    public class AppointmentController : Controller
    {
        // GET: Appoinment
        public ActionResult Index()
        {

            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();


        }
        public ActionResult OnlineAppointments()
        {


            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();


        }
        public ActionResult EditAppointment(int appointment_id)
        {


            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.appointment_id = appointment_id;
            return View();


        }
        public ActionResult PendingAppointments()
        {


            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();

        }
        public ActionResult Add(int patientId)
        {

            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }

        public ActionResult AddNew(int patientId)
        {

            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            ViewBag.patientId = patientId;
            return View();
        }

        public ActionResult AddNewonline()
        {

            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }

        public ActionResult InQueue()
        {

            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }

        public ActionResult Calender()
        {
            return View();
        }

        public void GetAppointmentInvoice(int appointmentId, string delivaryDate)
        {

            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "Appoinment/AppoinmentInvoiceCrystalReport?appoinmentId=" + appointmentId + "&delivaryDate=" + delivaryDate;
            string apidata = wbClient.DownloadString(downloadString);
            delivaryDate = delivaryDate == "null" ? DateTime.Now.ToString("dd/MM/yyyy") : delivaryDate;
            List<BillInvoiceModel> oAppoinmnetModel = JsonConvert.DeserializeObject<List<BillInvoiceModel>>(apidata);
            foreach (var item in oAppoinmnetModel)
            {
                item.logo_path = CoreRules.httpRequest() + item.logo_path;
                item.delivary_date = delivaryDate;
            }

            using (var reportDocument = new ReportDocument())
            {
                var path = Server.MapPath("~/Reports/Crystal Documents/Invoice/BillInvoice.rpt");
                reportDocument.Load(path);
                reportDocument.Database.Tables[0].SetDataSource(oAppoinmnetModel);
                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "AppoinmentPaymentInvoice");
            }
        }

        public void GetAppoinmentDueInvoice(int appoinmentId, string delivaryDate, int paidAmount)
        {

            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "Appoinment/AppoinmentInvoiceCrystalReport?appoinmentId=" + appoinmentId + "&delivaryDate=" + delivaryDate;
            string apidata = wbClient.DownloadString(downloadString);
            delivaryDate = delivaryDate == "null" ? DateTime.Now.ToString("dd/MM/yyyy") : delivaryDate;
            List<BillInvoiceModel> oAppoinmnetModel = JsonConvert.DeserializeObject<List<BillInvoiceModel>>(apidata);
            foreach (var item in oAppoinmnetModel)
            {
                item.logo_path = CoreRules.httpRequest() + item.logo_path;
                item.paid_amount = paidAmount;
                item.delivary_date = delivaryDate;
            }

            using (var reportDocument = new ReportDocument())
            {
                var path = Server.MapPath("~/Reports/Crystal Documents/Invoice/BillInvoice.rpt");
                reportDocument.Load(path);
                reportDocument.Database.Tables[0].SetDataSource(oAppoinmnetModel);
                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "AppoinmentPaymentInvoice");
            }
        }

        public ActionResult AppointmentDueList()
        {
            return View();
        }
    }
}