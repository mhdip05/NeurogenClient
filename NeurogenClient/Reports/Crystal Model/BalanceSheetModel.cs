using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Reports.Crystal_Model
{
    public class BalanceSheetModel
    {
        public int TotalPaidAppointment { get; set; }
        public int TotalAppointmentCharge { get; set; }
        public int TotalDueAppointment { get; set; }
        public int TotalPaidTest { get; set; }
        public int TotalTestCharge { get; set; }
        public int TotalExpencesAppointment { get; set; }
        public decimal total_diagnostic_expence { get; set; }
        public decimal extra_expences { get; set; }
        public int TotalDueTest { get; set; }
        public int TotalAssets { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }
        public string company_name { get; set; }
        public string address { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
    }
}