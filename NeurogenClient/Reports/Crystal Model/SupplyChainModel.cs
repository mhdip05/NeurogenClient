using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Reports.Crystal_Model
{
    public class SupplyChainModel
    {
        public string order_no { get; set; }
        public int po_master_id { get; set; }
        public int po_details_id { get; set; }
        public int raw_materials_id { get; set; }
        public string raw_materials_name { get; set; }
        public int uom_id { get; set; }
        public string uom_name { get; set; }
        public decimal quantity { get; set; }
        public decimal received_quantity { get; set; }
        public decimal rest_quantity { get; set; }
        public string received_status { get; set; }
        public decimal each_cost { get; set; }
        public string warehouse_name { get; set; }
        public string company_name { get; set; }
        public string company_address { get; set; }
        public string company_phone { get; set; }
        public string company_website { get; set; }
        public string company_mobile { get; set; }
        public string company_email { get; set; }
        public string company_zipcode { get; set; }
        public decimal total_cost { get; set; }
        public string supplier_name { get; set; }
        public string supplier_mobile { get; set; }
        public string supplier_phone { get; set; }
        public string supplier_address { get; set; }
        public string warehouse_address { get; set; }
        public string supplier_email { get; set; }
        public string order_created_date { get; set; }
        public string order_updated_date { get; set; }
        public string received_date { get; set; }
        public string note { get; set; }

    }
}