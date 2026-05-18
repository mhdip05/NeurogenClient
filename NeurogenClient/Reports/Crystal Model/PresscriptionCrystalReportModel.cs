using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Reports.Crystal_Model
{

    public class PresscriptionCrystalReportModel
    {
        public string appoinment_date { get; set; }
        public DateTime presscription_date { get; set; }
        public int appoinment_serial { get; set; }
        public int appoinment_id { get; set; }
        public int patient_id { get; set; }
        public int prescription_id { get; set; }
        public string appoinment_time { get; set; }
        public int doctor_registration_number { get; set; }
        public string full_name { get; set; }
        public string address { get; set; }
        public int nid_id { get; set; }
        public int age { get; set; }
        public double height { get; set; }
        public string blood_pressure { get; set; }
        public double weight { get; set; }
        public string gender { get; set; }
        public string blood_group { get; set; }
        public string doctor_name { get; set; }
        public string status { get; set; }
        public string dob { get; set; }
        public string logo_path { get; set; }
        public string need_admission { get; set; }
        public string phone { get; set; }
        public string diease_name { get; set; }
        public string com_address { get; set; }
        public string zip_code { get; set; }
        public string com_email { get; set; }
        public string com_phone { get; set; }
        public string com_web { get; set; }
        public string com_mobile { get; set; }
        public string com_name { get; set; }

        public List<ComplainModel> complainInfo { get; set; }
        public List<TestTypeModel> testTypeInof { get; set; }
        public List<SuggestionModel> suggestionInfo { get; set; }
        public List<MedicineModel> medicineInfo { get; set; }
        public List<HealthInfoModel> HealthInfo { get; set; }
        public List<DrugAllergies> DrugAllergiesInfo { get; set; }


    }

    public class ComplainModel
    {
        public string chief_complaints { get; set; }
        public string chief_complaints_duration { get; set; }
    }

    public class TestTypeModel
    {
        public string test_type_name { get; set; }
    }

    public class SuggestionModel
    {
        public string suggestion_name { get; set; }
    }

    public class MedicineModel
    {
        public string medicine_name { get; set; }
        public string medicine_power { get; set; }
        public string dosage { get; set; }
        public string how_long { get; set; }
        public string route_of_administration { get; set; }
        public string rules { get; set; }
    }

    public class HealthInfoModel
    {
        public string health_condition_name { get; set; }
    }

    public class DrugAllergies
    {
        public string drug_alergies_name { get; set; }
    }


}
    
