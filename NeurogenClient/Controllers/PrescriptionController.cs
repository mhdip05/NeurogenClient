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
//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Shared;
using Newtonsoft.Json;
//using HMSDevelopmentClient.Reports.crystal_models;

namespace NeurogenClient.Controllers
{
    public class PrescriptionController : Controller
    {
        // GET: Presscription
        public ActionResult Index()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
           
        }
        public ActionResult View(int presscritionId)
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
            //ViewBag.presscriptionId = presscritionId;
            //ViewBag.hospital_id = hospital_id;
            //return View();
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
        }
        public ActionResult Medicine()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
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

            //return View();
        }

        public ActionResult Generic()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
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

            //return View();
        }
        public ActionResult TestType()
        {

            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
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

            //return View();
        }

        public ActionResult AdditionalData()
        {
            return View();
          
        }
        public ActionResult NewPrescription(int patientId,int appointmentId)
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            ViewBag.parientId = patientId;
            ViewBag.appointmentId = appointmentId;
            return View();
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
        
            //ViewBag.role_type_id = role_type_id;
            //ViewBag.role_name = role_name;
            //ViewBag.hospital_id = hospital_id;
            //return View();
        }
        public ActionResult OldPresscription(int presscriptionId, int patientId)
        {

            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            ViewBag.presscriptionId = presscriptionId;
            ViewBag.patientId = patientId;
            return View();
            //string employee_user_name = (string)Session["employee_user_name"];
            //string employee_id = (string)Session["employee_id"];
            //string role_type_id = (string)Session["role_type_id"];
            //string role_name = (string)Session["role_name"];
            //string employee_name = (string)Session["employee_name"];
            //string hospital_id = (string)Session["hospital_id"];

            //ViewBag.presscriptionId = presscriptionId;
            //ViewBag.patientId = patientId;
            //ViewBag.hospital_id = hospital_id;

            //return View();
        }
        public ActionResult PresscriptionListForPatient(int patientid)
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            ViewBag.patientid = patientid;
            return View();
        }
        public ActionResult PatientHistory(int patientId)
        {

            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            ViewBag.patientId = patientId;
            return View();
            //string employee_user_name = (string)Session["employee_user_name"];
            //string employee_id = (string)Session["employee_id"];
            //string role_type_id = (string)Session["role_type_id"];
            //string role_name = (string)Session["role_name"];
            //string employee_name = (string)Session["employee_name"];
            //string hospital_id = (string)Session["hospital_id"];
            //ViewBag.parientId = patientId;
            //ViewBag.hospital_id = hospital_id;

            //return View();
        }
        public ActionResult PresscriptionPrint()
        {
            string roleid = (string)Session["user_role_id"];
            string userid = (string)Session["user_au_id"];
            string companyId = (string)Session["company_id"];
            ViewBag.companyId = companyId;
            return View();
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

            //return View();
        }
        public void GetPrescriptionCrystalReport(int patientId, int presscriptionId)
        {

            WebClient wbClient = new WebClient();

            string pressCriptiondata = CoreRules.httpRequest() + "Presscription/GetPresscriptionData?patientId=" + patientId + "&presscriptionId=" + presscriptionId;
            string pressApidata = wbClient.DownloadString(pressCriptiondata);
            List<PresscriptionCrystalReportModel> oPresscriptionCrystalReportModels = JsonConvert.DeserializeObject<List<PresscriptionCrystalReportModel>>(pressApidata);     

            string pressComplain = CoreRules.httpRequest() + "Presscription/GetPresscriptionComplaints?presscriptionId=" + presscriptionId;
            string ComplainApidata = wbClient.DownloadString(pressComplain);
            List<ComplainModel> oPresscomplain = JsonConvert.DeserializeObject<List<ComplainModel>>(ComplainApidata);
//
            string pressTestType = CoreRules.httpRequest() + "Presscription/GetPresscriptionTestType?presscriptionId=" + presscriptionId;
            string testType = wbClient.DownloadString(pressTestType);
            List<TestTypeModel> otestType = JsonConvert.DeserializeObject<List<TestTypeModel>>(testType);

            string pressSuggestion = CoreRules.httpRequest() + "Presscription/GetPresscriptionSuggestion?presscriptionId=" + presscriptionId;
            string suggestion = wbClient.DownloadString(pressSuggestion);
            List<SuggestionModel> osuggestion = JsonConvert.DeserializeObject<List<SuggestionModel>>(suggestion);

            string pressMedicine = CoreRules.httpRequest() + "Presscription/GetPresscriptionMedicin?presscriptionId=" + presscriptionId;
            string medicine = wbClient.DownloadString(pressMedicine);
            List<MedicineModel> omedicine = JsonConvert.DeserializeObject<List<MedicineModel>>(medicine);

            string pressHealthInfo = CoreRules.httpRequest() + "Presscription/GetPresscriptionHealthcondition?presscriptionId=" + presscriptionId;
            string healthInfo = wbClient.DownloadString(pressHealthInfo);
            List<HealthInfoModel> ohealthInfo = JsonConvert.DeserializeObject<List<HealthInfoModel>>(healthInfo);

            string pressDrugAllergies = CoreRules.httpRequest() + "Presscription/GetPresscriptionDrugAllergies?presscriptionId=" + presscriptionId;
            string drugAllergies = wbClient.DownloadString(pressDrugAllergies);
            List<DrugAllergies> odrugAllergies = JsonConvert.DeserializeObject<List<DrugAllergies>>(drugAllergies);


            using (var reportDocument = new ReportDocument())
            {
                reportDocument.Load(Server.MapPath("~/Reports/PresscriptionReport.rpt"));
                reportDocument.Database.Tables[0].SetDataSource(oPresscriptionCrystalReportModels);
                reportDocument.Database.Tables[1].SetDataSource(oPresscomplain);
                reportDocument.Database.Tables[2].SetDataSource(otestType); 
                reportDocument.Database.Tables[3].SetDataSource(osuggestion);
                reportDocument.Database.Tables[4].SetDataSource(omedicine);
                reportDocument.Database.Tables[5].SetDataSource(ohealthInfo);
                reportDocument.Database.Tables[6].SetDataSource(odrugAllergies);
   
               
                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "PresscriptionReport" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));
            }
        }



    }
}