using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Reports.Crystal_Model
{
    public class PaymentMethod
    {
        public string payment_method_name { get; set; }
        public decimal amount { get; set; }
        public int payment_method_id { get; set; }
    }

    public class ExpensePaymentMethod
    {
        public string payment_method_name { get; set; }
        public decimal amount { get; set; }
        public int payment_method_id { get; set; }
    }
    public class AppointmentIncomeModel
    {
        public string payment_method_name { get; set; }
        public string payment_filter_name { get; set; }
        public int payment_method_id { get; set; }
        public decimal appointment_income_amount { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }
    }

    public class DiagNosticIncomeModel
    {
        public string payment_method_name { get; set; }
        public int payment_method_id { get; set; }
        public decimal diagnostic_income_amount { get; set; }
    }

    public class ExtraIncomeModel
    {
        public string payment_method_name { get; set; }
        public int payment_method_id { get; set; }
        public decimal extra_income_amount { get; set; }
    }


    public class ExtraExpanseModel
    {
        public string payment_method_name { get; set; }
        public int payment_method_id { get; set; }
        public decimal extra_expanse_amount { get; set; }
    }

    public class AppointmentExpanseModel
    {
        public string payment_method_name { get; set; }
        public int payment_method_id { get; set; }
        public decimal appointment_expanse_amount { get; set; }
    }

    public class SupplierExpanseModel
    {
        public string payment_method_name { get; set; }
        public int payment_method_id { get; set; }
        public decimal supplier_expanse_amount { get; set; }
    }
}