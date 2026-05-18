using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using NeurogenClient.Models;
using NeurogenClient.Reports.Crystal_Model;
using Newtonsoft.Json;

namespace NeurogenClient.Controllers
{
    public class ReportsController : Controller
    {
        public ActionResult CashFlowReport()
        {
            return View();
        }
        public ActionResult PatientReport()
        {
            return View();
        }
        public ActionResult AppointmentReport()
        {        
            return View();
        }
        public ActionResult DiagNosticTestReport()
        {
            return View();
        }
        public void CashFlowInvoice(string from_date, string to_date)
        {

            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "Reports/GetCashFlowReport?from_date=" + from_date + "&to_date=" + to_date;
            string apidata = wbClient.DownloadString(downloadString);

            List<CashFlowModel> oAppoinmnetModel = JsonConvert.DeserializeObject<List<CashFlowModel>>(apidata);
            foreach (var item in oAppoinmnetModel)
            {
                item.logo_path = CoreRules.httpRequest() + item.logo_path;
            }
            var reportDocument = new ReportDocument();

            reportDocument.Load(Server.MapPath("~/Reports/Crystal Documents/Invoice/CashFlowInvoice.rpt"));
            reportDocument.SetDataSource(oAppoinmnetModel);
            reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CashFlowInvoice_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));

        }

        public void PrintAppointmentReport(string from_date, string to_date, int product_service_id, int product_subservice_id, int employee_id, int patient_id, int payment_method_id)
        {

            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "Reports/PrintAppointmentReport?from_date=" + from_date + "&to_date=" + to_date + "&product_service_id=" + product_service_id + "&product_subservice_id=" + product_subservice_id + "&employee_id=" + employee_id + "&patient_id=" + patient_id + "&payment_method_id=" + payment_method_id;
            string apidata = wbClient.DownloadString(downloadString);

            List<AppointmentReportModel> oAppoinmnetModel = JsonConvert.DeserializeObject<List<AppointmentReportModel>>(apidata);
            foreach (var item in oAppoinmnetModel)
            {
                item.from_date = from_date;
                item.to_date = to_date;
            }
           
            var reportDocument = new ReportDocument();
            var path = Server.MapPath("~/Reports/Crystal Documents/AppointmentReport.rpt");
            reportDocument.Load(path);
            reportDocument.Database.Tables[0].SetDataSource(oAppoinmnetModel);
            reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "ProductionReport_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));

        }

        public void PrintDiagnosticReport(string from_date, string to_date, int test_type_category_id, int test_name_id, int patient_id)
        {

            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "Reports/PrintTestReport?from_date=" + from_date + "&to_date=" + to_date + "&test_type_category_id=" + test_type_category_id + "&test_name_id=" + test_name_id + "&patient_id=" + patient_id;
            string apidata = wbClient.DownloadString(downloadString);

            List<DiagnosticTestReportModel> reportModel = JsonConvert.DeserializeObject<List<DiagnosticTestReportModel>>(apidata);
            foreach (var item in reportModel)
            {
                item.from_date = from_date;
                item.to_date = to_date;
            }

            var reportDocument = new ReportDocument();
            var path = Server.MapPath("~/Reports/Crystal Documents/DiagnosticReport.rpt");
            reportDocument.Load(path);
            reportDocument.Database.Tables[0].SetDataSource(reportModel);
            reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "DiagnosticTestReport_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));

        }
    }
}