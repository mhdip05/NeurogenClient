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
    public class InvoiceController : Controller
    {
        // GET: Invoice
        public ActionResult Index()
        {
            return View();
        }
        public void GetBillInvoiceReport(int proforma_invoice_id) //1
        {

            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "PI/ProformaCrystal?proformaid=" + proforma_invoice_id;
            string apidata = wbClient.DownloadString(downloadString);
            List<BillInvoiceModel> oBillInvoiceModel = JsonConvert.DeserializeObject<List<BillInvoiceModel>>(apidata);

            var urlconfig = CoreRules.httpRequest();
            foreach (var item in oBillInvoiceModel)
            {
                item.logo_path = urlconfig + item.logo_path;
            }

            using (var reportDocument = new ReportDocument())
            {
                reportDocument.Load(Server.MapPath("~/Reports/crystal_documents/invoice/BillInvoice"));
                reportDocument.SetDataSource(oBillInvoiceModel);
                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "ProFormaInvoiceReport_" + oBillInvoiceModel[0].appoinment_serial + "_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));
            }
        }
    }
}