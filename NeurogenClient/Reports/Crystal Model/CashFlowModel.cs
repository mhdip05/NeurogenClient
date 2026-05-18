using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Reports.Crystal_Model
{
    public class CashFlowModel
    {
            public string logo_path { get; set; }
            public string adjustment_criteria { get; set; }
            public int adjustment_amount { get; set; }
            public int total_charge { get; set; }
            public int paid_amount { get; set; }
            public int due_amount { get; set; }
            public string address_1 { get; set; }
            public string source_type { get; set; }         
            public string company_name { get; set; }
    }
    
}