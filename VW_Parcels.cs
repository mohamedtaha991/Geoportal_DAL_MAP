using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_Map
{
    public class VW_Parcels
    {
        [Key]
        public int OBJECTID { get; set; }
        public short? Parcel_ID { get; set; }
        public string? Parcel_Code { get; set; }
        public string? Parcel_Name { get; set; }
        public int? Region_Name { get; set; }
        public string? Region_Name_TXT { get; set; }
        public short? Branch_Name { get; set; }
        public string? Branche_Name_TXT { get; set; }
        public int? Government_NAME { get; set; }
        public string? Distric_Name { get; set; }
        public short? Muncipalty_Name { get; set; }
        public short? Land_Use { get; set; }
        public string? LandUses_TXT { get; set; }
        public short? Parcel_Status { get; set; }
        public string? Parcel_Statuses_TXT { get; set; }
        public short? Execution_Status { get; set; }
        public string? Execution_Statuses_TXT { get; set; }
        public short? Parcel_Ownership { get; set; }
        public string? Parcel_Ownershipes_TXT { get; set; }
        public short? Ownership_Document_type { get; set; }
        public string? Ownership_Document_Types_TXT { get; set; }
        public string? Ownership_Document_Number { get; set; }
        public decimal? Parcel_Area { get; set; }
        public decimal? Ownership_Document_Area { get; set; }
        public short? Surveying_Status { get; set; }
        public string? Surveying_Statuses_TXT { get; set; }
        public short? AMPUTION_Statues { get; set; }
        public string? Amputation_Statuses_TXT { get; set; }
        public short? Realstate_Evaution_Status { get; set; }
        public string? Realstate_Evaution_Statuses_TXT { get; set; }
        public short? Realstate_Evaluation_Year { get; set; }
        public string? PLAN_NO { get; set; }
        public string? Parcel_No { get; set; }
        public short? Urban_Space_Status { get; set; }
        public string? Urban_Space_Statuses_TXT { get; set; }
        public short? Urban_Area_Status { get; set; }
        public string? Urban_Area_Statuses_TXT { get; set; }
        public string? North { get; set; }
        public string? EAST { get; set; }
        public string? NOTE { get; set; }
        public short? Investment_status { get; set; }
        public string? Investement_TXT { get; set; }
        public string? Ownership_Document_Date { get; set; }
        public short? City_Name { get; set; }
        public string? City_Names_TXT { get; set; }
        public string? Governatre_TXT { get; set; }
   
        public short? registered { get; set; }
        
        public string? Muncipalty_1 { get; set; }

    }
}


