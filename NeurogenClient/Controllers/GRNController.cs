using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERPClient.Reports.crystal_models;
using NeurogenClient.Models;
using Newtonsoft.Json;

namespace NeurogenClient.Controllers
{
    public class GRNController : Controller
    {

        // GET: GRN
        public ActionResult Index()
        {
            return View();
        } // GET: GRN
        public ActionResult ApprovedPO()
        {
            return View();
        }
        public ActionResult View(string order_no)
        {
            ViewBag.order_no = order_no;
            return View();
        }
        public ActionResult AddToInventory(int receive_master_id,int receive_details_id)
        {
            ViewBag.receive_details_id = receive_details_id;
            ViewBag.receive_master_id = receive_master_id;
            return View();
        } 
        public ActionResult ReceivedList()
        {
            
            return View();
        }

        public ActionResult InHouseGRNList()
        {
            return View();
        }

        public ActionResult InHouseGRN(int requisition_master_id)
        {
            ViewBag.requisition_master_id = requisition_master_id;
            return View();
        }

     
        public ActionResult Add()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];

//            string ConName = "Receiving";
//            string ActionName = "add";
//            if ((roleid == null || roleid == string.Empty) && (userid == null || userid == string.Empty) && (companyId == null || companyId == string.Empty))
//            {
//                Response.Redirect("/Login/Index");
//            }
//            bool permission = CoreRules.UserPermission(roleid, userid, ConName, ActionName);
//            if (!permission)
//                Response.Redirect("/Error/Index");

            ViewBag.receive_master_id = "0";

            if (Request.QueryString["receive_master_id"] != null)
            {
                ViewBag.receive_master_id = Request.QueryString["receive_master_id"];
            }
            ViewBag.po_master_id = "0";

            if (Request.QueryString["po_master_id"] != null)
            {
                ViewBag.po_master_id = Request.QueryString["po_master_id"];
            }
            return View();
        }
//
//        public ActionResult PurchaseReceive()
//        {
//            return View();
//        }

//        public void GetCustomerInfoReport(int receive_details_id)
//        {
//
//            try
//            {
//                WebClient wbClient = new WebClient();
//                string downloadString = CoreRules.httpRequest() + "receiving/GetReceivingDetailsWithBarcode?receive_details_id=" + receive_details_id;
//                string apidata = wbClient.DownloadString(downloadString);
//                List<ProductBarcodeModel> oProductBarcodeReportModels = JsonConvert.DeserializeObject<List<ProductBarcodeModel>>(apidata);
//                using (ReportDocument reportDocument = new ReportDocument())
//                {
//                    reportDocument.Load(Server.MapPath("~/Reports/crystal_documents/ProductBarcode.rpt"));
//                    reportDocument.SetDataSource(oProductBarcodeReportModels);
//                    reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "oProductBarcodeReportModels" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));
//                }
//            }
//            catch (Exception)
//            {
//
//                throw;
//            }
//
//
//
//
//
//
//        }
    }
}