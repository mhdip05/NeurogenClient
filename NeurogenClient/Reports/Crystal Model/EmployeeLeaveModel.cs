using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ERPClient.Reports.crystal_models
{
    public class EmployeeLeaveModel
    {
        public int employee_leave_master_id { set; get; }

        public string from_date { set; get; }

        public string to_date { set; get; }

        public int total_days { set; get; }

        public string compnay_name { set; get; }

        public int employee_id { set; get; }

        public string employee_name { set; get; }

        public string branch_name { set; get; }

        public string branch_address { set; get; }

        public string employee_code { set; get; }

        public int department_id { set; get; }

        public string department_name { set; get; }

        public int designation_id { set; get; }

        public string designation_name { get; set; }

        public string address_while_on_leave { set; get; }

        public string nature_of_leave { set; get; }

        public string nature_type { get; set; }

        public string specific_reason { set; get; }

        public string details_of_leave { set; get; }

        public int handed_over_employee_id { set; get; }

        public string handed_over_employee_name { set; get; }

        public int handed_over_department_id { set; get; }

        public string handed_over_department_name { set; get; }

        public string handed_over_employee_code { set; get; }

        public int handed_over_designation_id { set; get; }

        public string handed_over_designation_name { set; get; }

        public string taken_casual_leave { set; get; }
        public string taken_sick_leave { set; get; }
        public string taken_earned_leave { set; get; }

        public string remain_casual_leave { set; get; }
        public string reamin_sick_leave { set; get; }
        public string remain_earned_leave { set; get; }

        public string status { set; get; }

        public string comment { get; set; }

        public string apply_date { get; set; }

        public string hr_approval_date { get; set; }

        public string hod_approval_date { get; set; }

        public string hod_comment { get; set; }

        public string hr_status { get; set; }
        public string next_date { get; set; }


        
    }
}