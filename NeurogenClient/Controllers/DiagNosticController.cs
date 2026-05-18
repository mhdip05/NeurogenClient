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
    public class DiagNosticController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult TestTypeCategory()
        {
            return View();
        }

        public ActionResult ReceiveTest()
        {
            return View();
        }

        public ActionResult ReadyToDeliver()
        {
            return View();
        }

        public ActionResult DeliveryToFrontDesk()
        {
            return View();
        }

        public ActionResult ViewRequisition()
        {
            return View();
        }

        public ActionResult GetDiagNosticRequisition()
        {
            return View();
        }

        public ActionResult PendingJobList()
        {
            return View();
        }

        public ActionResult TestDeliveredList()
        {
            return View();
        }
        
        public ActionResult DiagnosticDueList()
        {
            return View();
        }

        public ActionResult DiagNosticTest(int patientId, int clientId)
        {
            ViewBag.patientId = patientId;
            ViewBag.clientId = clientId;
            return View();
        }

        public void GetDiagnosticTestInvoice(int diagnostic_lab_test_id)
        {
            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "DiagNostic/GetDiagnosticTestInvoice?diagnostic_lab_test_id=" + diagnostic_lab_test_id;
            string apidata = wbClient.DownloadString(downloadString);
            List<DiagNosticTestModel> oDiagNosticTestModels = JsonConvert.DeserializeObject<List<DiagNosticTestModel>>(apidata);

            foreach (var item in oDiagNosticTestModels)
            {
                item.logo_path = CoreRules.httpRequest() + item.logo_path;
                if (item.adjustment_amount > 0)
                {
                    item.discount_label = "(Discounted By - " + item.adjustment_criteria + ")";
                }
            }
            using (var reportDocument = new ReportDocument())
            {
                var path = Server.MapPath("~/Reports/Crystal Documents/Invoice/DiagnosticTestInvoiceReport.rpt");
                // var path = Server.MapPath("~/Reports/Crystal Documents/SupplyChain/PurchaseOrderToSupplierReport.rpt");
                reportDocument.Load(path);
                reportDocument.Database.Tables[0].SetDataSource(oDiagNosticTestModels);
                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "Diagnostic_test_report_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));
            }
        }
    }
}