using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Reports.Crystal_Model
{
    public class DiagNosticTestModel
    {
        public int patient_id { get; set; }
        public string full_name { get; set; }
        public string gender { get; set; }
        public string dob { get; set; }
        public string phone_no { get; set; }
        public string address { get; set; }
        public string company_name { get; set; }
        public string company_address { get; set; }
        public decimal paid_amount { get; set; }
        public decimal due_amount { get; set; }
        public string word_amount { get; set; }
        public string logo_path { get; set; }
        public int diagnostic_lab_test_id { get; set; }
        public string test_type_category_name { get; set; }
        public string test_name { get; set; }
        public decimal price { get; set; }
        public decimal adjustment_amount { get; set; }
        public string adjustment_criteria { get; set; }
        public decimal payable_amount { get; set; }
        public string remarks { get; set; }
        public string status { get; set; }
        public string estimated_delivery_date { get; set; }
        public string refered_by { get; set; }
        public string created_date { get; set; }
        public string patient_code { get; set; }
        public string discount_label { get; set; }
        public string test_code { get; set; }
    }
}