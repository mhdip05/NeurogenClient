using System;
using System.Collections.Generic;
using System.Globalization;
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
    public class RequisitionController : Controller
    {

        // Author- MH Dip. Date- 09/02/2020  Neurogen Purchase Order
        public ActionResult PurchaseOrderList()
        {
            return View();
        }

     
        public void PurchaseOrderReport(int po_master_id)
        {
                        WebClient wbClient = new WebClient();
                        string downloadString = CoreRules.httpRequest() + "Requisition/PurchaseOrderReport?po_master_id=" + po_master_id;
                        string apidata = wbClient.DownloadString(downloadString);
                        List<SupplyChainModel> sChain = JsonConvert.DeserializeObject<List<SupplyChainModel>>(apidata);
            
                        var urlconfig = CoreRules.httpRequest();

                        using (var reportDocument = new ReportDocument())
                        {

                            var path = Server.MapPath("~/Reports/Crystal Documents/SupplyChain/PurchaseOrderReport.rpt");
                            reportDocument.Load(path);
                            reportDocument.Database.Tables[0].SetDataSource(sChain);

                            reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "Purchase_order_receive_report_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));
                        }

        }

        public void PurchaseOrderToSupplierReport(int po_master_id)
        {
            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "Requisition/OrderToSupplierReport?po_master_id=" + po_master_id;
            string apidata = wbClient.DownloadString(downloadString);
            List<SupplyChainModel> sChain = JsonConvert.DeserializeObject<List<SupplyChainModel>>(apidata);

            var urlconfig = CoreRules.httpRequest();

            using (var reportDocument = new ReportDocument())
            {

                var path = Server.MapPath("~/Reports/Crystal Documents/SupplyChain/PurchaseOrderToSupplierReport.rpt");
                reportDocument.Load(path);
                reportDocument.Database.Tables[0].SetDataSource(sChain);

                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "Purchase_order_to_supplier_report_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));
            }

        }

    }
}