using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Reports.Crystal_Model
{
    public class DiagnosticTestReportModel
    {
        public int diagnostic_lab_test_id { get; set; }
        public string test_code { get; set; }
        public int patient_id { get; set; }
        public decimal paid_amount { get; set; }
        public decimal due_amount { get; set; }
        public string status { get; set; }
        public string estimated_delivery_date { get; set; }
        public string final_delivery_date { get; set; }
        public decimal cost_price { get; set; }
        public decimal price { get; set; }
        public string full_name { get; set; }
        public string test_type_category_name { get; set; }
        public string company_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string address_1 { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }
    }
}