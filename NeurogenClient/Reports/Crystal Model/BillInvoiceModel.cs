using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Reports.Crystal_Model
{
    public class BillInvoiceModel
    {

            public int patient_id { get; set; }
            public string full_name { get; set; }
            public string gender { get; set; }
            public string dob { get; set; }
            public string phone_no { get; set; }
            public string address { get; set; }
            public string reffered_by { get; set; }
            public string reffered_by_name { get; set; }
            public string responsible_persone_name { get; set; }
            public string appoinment_date { get; set; }
            public string app_time { get; set; }
            public int appoinment_serial { get; set; }
            public string product_subservice_ids { get; set; }
            public string company_name { get; set; }
            public string company_address { get; set; }
            public int total_amount { get; set; }
            public int discount { get; set; }
            public int paid_amount { get; set; }
            public int due_amount { get; set; }
            public int product_subservice_id { get; set; }
            public string product_subservice_name { get; set; }
            public decimal service_price { get; set; }
            public string image_url { get; set; } 
            public string word_amount { get; set; }
            public string logo_path { get; set; }
            public string patient_code { get; set; }
            public string custom_reffered_by { get; set; }
            public string delivary_date { get; set; }
            

    }
    
}