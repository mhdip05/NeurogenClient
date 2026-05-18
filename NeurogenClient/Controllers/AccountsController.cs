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
    public class AccountsController : Controller
    {
        // GET: Accounts
        public ActionResult IncomeHead()
        {
            return View();
        }

        public ActionResult AddIncome()
        {
            return View();
        }

        public ActionResult ExpenseHead()
        {
            return View();
        }

        public ActionResult AddExpense()
        {
            return View();
        }
        public ActionResult BalanceSheet()
        {
            return View();
        }

        public ActionResult CreatePayment()
        {
            return View();
        }



        public void PrintBalanceSheet(string from_date, string to_date)
        {

            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "Accounts/GetBalanceSheet?from_date=" + from_date + "&to_date=" + to_date + "&type=Report";
            string apidata = wbClient.DownloadString(downloadString);
            List<BalanceSheetModel> reportModel = JsonConvert.DeserializeObject<List<BalanceSheetModel>>(apidata);

            string expences = CoreRules.httpRequest() + "Accounts/TotalExpenceByDate?from_date=" + from_date + "&to_date=" + to_date;
            string expencesApi = wbClient.DownloadString(expences);
            List<ExtraExpencesModel> oExpence = JsonConvert.DeserializeObject<List<ExtraExpencesModel>>(expencesApi);

            foreach (var item in reportModel)
            {
                item.from_date = from_date;
                item.to_date = to_date;
            }

            var reportDocument = new ReportDocument();
            var path = Server.MapPath("~/Reports/Crystal Documents/BalanceSheet.rpt");
            reportDocument.Load(path);
            reportDocument.Database.Tables[0].SetDataSource(reportModel);
            reportDocument.Database.Tables[1].SetDataSource(oExpence);

            reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "BalanceSheet_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));

        }

        public void PrintBalanceSheetMaster(int payment_method_id, string payment_filter_name, string from_date, string to_date)
        {

            WebClient wbClient = new WebClient();

            string appointmentIncomeCollection = CoreRules.httpRequest() + "Accounts/AppointmentIncomeCollection?payment_method_id=" + payment_method_id + "&from_date="+from_date+"&to_date="+to_date+ "";
            string apiDataAppointmentIncomeCollection = wbClient.DownloadString(appointmentIncomeCollection);
            List<AppointmentIncomeModel> appointmentIncomeModel = JsonConvert.DeserializeObject<List<AppointmentIncomeModel>>(apiDataAppointmentIncomeCollection);

            string diagnosticIncomeCollection = CoreRules.httpRequest() + "Accounts/DiagnosticIncomeCollection?payment_method_id=" + payment_method_id + "&from_date=" + from_date + "&to_date=" + to_date + "";
            string apiDataDiagnosticIncomeCollection = wbClient.DownloadString(diagnosticIncomeCollection);
            List<DiagNosticIncomeModel> diagNosticIncomeModel = JsonConvert.DeserializeObject<List<DiagNosticIncomeModel>>(apiDataDiagnosticIncomeCollection);

            string extraIncomeCollection = CoreRules.httpRequest() + "Accounts/ExtraIncomeCollection?payment_method_id=" + payment_method_id + "&from_date=" + from_date + "&to_date=" + to_date + "";
            string apiDataExtraIncomeCollection = wbClient.DownloadString(extraIncomeCollection);
            List<ExtraIncomeModel> extraIncomeModel = JsonConvert.DeserializeObject<List<ExtraIncomeModel>>(apiDataExtraIncomeCollection);
//
            string extraExpanse = CoreRules.httpRequest() + "Accounts/ExtraExpanse?payment_method_id=" + payment_method_id + "&from_date=" + from_date + "&to_date=" + to_date + "";
            string apiDataextraExpanse = wbClient.DownloadString(extraExpanse);
            List<ExtraExpanseModel> extraExpanseModel = JsonConvert.DeserializeObject<List<ExtraExpanseModel>>(apiDataextraExpanse);

            string appointmentExpance = CoreRules.httpRequest() + "Accounts/AppointmentExpance?payment_method_id=" + payment_method_id + "&from_date=" + from_date + "&to_date=" + to_date + "";
            string apiDataAppointmentExpance = wbClient.DownloadString(appointmentExpance);
            List<AppointmentExpanseModel> appointmentExpanseModel = JsonConvert.DeserializeObject<List<AppointmentExpanseModel>>(apiDataAppointmentExpance);

            string supplierExpanse = CoreRules.httpRequest() + "Accounts/SupplierExpanse?payment_method_id=" + payment_method_id + "&from_date=" + from_date + "&to_date=" + to_date + "";
            string apiDataSupplierExpanse = wbClient.DownloadString(supplierExpanse);
            List<SupplierExpanseModel> supplierExpanseModel = JsonConvert.DeserializeObject<List<SupplierExpanseModel>>(apiDataSupplierExpanse);

            string totalIncome = CoreRules.httpRequest() + "Accounts/GetTotalIncomeByPaymentMethod?payment_method_id=" + payment_method_id + "&from_date=" + from_date + "&to_date=" + to_date + "";
            string apiTotalIncome = wbClient.DownloadString(totalIncome);
            List<PaymentMethod> totalIncomeModel = JsonConvert.DeserializeObject<List<PaymentMethod>>(apiTotalIncome);

            string totalExpense = CoreRules.httpRequest() + "Accounts/GetTotalExpenseByPaymentMethod?payment_method_id=" + payment_method_id + "&from_date=" + from_date + "&to_date=" + to_date + "";
            string apiTotalExpense = wbClient.DownloadString(totalExpense);
            List<ExpensePaymentMethod> totalExpenseModel = JsonConvert.DeserializeObject<List<ExpensePaymentMethod>>(apiTotalExpense);

            foreach (var item in appointmentIncomeModel)
            {
                item.payment_filter_name = payment_filter_name;
                item.from_date = from_date;
                item.to_date = to_date;
            }

            var reportDocument = new ReportDocument();
            var path = Server.MapPath("~/Reports/Crystal Documents/BalanceSheetMaster.rpt");
            reportDocument.Load(path);
            reportDocument.Database.Tables[0].SetDataSource(appointmentIncomeModel);
            reportDocument.Database.Tables[1].SetDataSource(diagNosticIncomeModel);
            reportDocument.Database.Tables[2].SetDataSource(extraIncomeModel);
            reportDocument.Database.Tables[3].SetDataSource(extraExpanseModel);
            reportDocument.Database.Tables[4].SetDataSource(appointmentExpanseModel);
            reportDocument.Database.Tables[5].SetDataSource(supplierExpanseModel);
            reportDocument.Database.Tables[6].SetDataSource(totalIncomeModel);
            reportDocument.Database.Tables[7].SetDataSource(totalExpenseModel);

            reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "BalanceSheetMaster" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));

        }

    }
}