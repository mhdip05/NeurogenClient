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
    public class HRMSController : Controller
    {
        // GET: HRMS

        public ActionResult payroll()
        {
            return View();
        }
        public ActionResult AddEmployeeSalary()
        {
            return View();
        }
        public ActionResult CreatePayroll(int emp_id, int year, string month_name, int month_no)
        {
            ViewBag.emp_id = emp_id;
            ViewBag.year = year;
            ViewBag.month_name = month_name;
            ViewBag.month_no = month_no;

            return View();
        }
        public ActionResult payrollSlip()
        {
            return View();
        }
        public ActionResult leaveForm()
        {
            return View();
        }

        public ActionResult otherStaffLeaveFrom()
        {
            return View();
        }


        public ActionResult employeeleaveList()
        {
            return View();
        }

        public ActionResult personalleaveList()
        {
            return View();
        }

        public ActionResult departMentLeaveList()
        {
            return View();
        }
         public ActionResult LeaveListForHR()
        {
            return View();
        }

        public ActionResult viewEmployeOwnLeave(int emp_id, int employee_leave_master_id)
        {
            ViewBag.emp_id = emp_id;
            ViewBag.employee_leave_master_id = employee_leave_master_id;
            return View();
        }

        public ActionResult editEmployeOwnLeave(int emp_id, int employee_leave_master_id)
        {
            ViewBag.emp_id = emp_id;
            ViewBag.employee_leave_master_id = employee_leave_master_id;
            return View();
        }

        public ActionResult hrLeaveView(int emp_id, int employee_leave_master_id)
        {
            ViewBag.emp_id = emp_id;
            ViewBag.employee_leave_master_id = employee_leave_master_id;
            return View();
        }

        public ActionResult departMentHeadLeaveView(int emp_id, int employee_leave_master_id)
        {
            ViewBag.emp_id = emp_id;
            ViewBag.employee_leave_master_id = employee_leave_master_id;
            return View();
        }



        public void viewLeaveReport(int employee_leave_master_id)
        {
            WebClient wbClient = new WebClient();
            string downloadString = CoreRules.httpRequest() + "HRMS/viewLeaveReport?&employee_leave_master_id=" + employee_leave_master_id ;
            string apidata = wbClient.DownloadString(downloadString);
            List<EmployeeLeaveModel> employeeLeaveModel = JsonConvert.DeserializeObject<List<EmployeeLeaveModel>>(apidata);


            using (var reportDocument = new ReportDocument())
            {

                var path = Server.MapPath("~/Reports/Crystal Documents/employeeLeaveReport.rpt");
                reportDocument.Load(path);
                reportDocument.Database.Tables[0].SetDataSource(employeeLeaveModel);

                reportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "employee_leave_report_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm_tt"));
            }
        }
    }
}