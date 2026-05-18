using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Reports.Crystal_Model
{
    public class AppointmentReportModel
    {
        public int appoinment_id { get; set; }
        public int patient_id { get; set; }
        public string full_name { get; set; }
        public string emp_firstname { get; set; }
        public string emp_lastname { get; set; }
        public string responsible_person { get; set; }
        public string product_service_name { get; set; }
        public string product_subservice_name { get; set; }
        public string app_date { get; set; }
        public string app_time { get; set; }
        public string appoinment_type { get; set; }
        public int total_charge { get; set; }
        public int paid_amount { get; set; }
        public int due_amount { get; set; }
        public int commiossion_expence { get; set; }
        public string payment_method_name { get; set; }
        public string company_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string address_1 { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }
    }
}