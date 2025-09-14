using System.ComponentModel.DataAnnotations;

namespace DAL_Map
{
    public class PARCEL
    {
        [Key]
        public int OBJECTID { get; set; }
        public short? PARCEL_ID { get; set; }
        public string? Parcel_Code { get; set; }
        public string? Parcel_Name { get; set; }
        public int? Region_Name { get; set; }
        public short? Branch_Name { get; set; }
        public short? City_Name { get; set; }
        public string? Distric_Name { get; set; }
     //   public string? Muncipalty { get; set; }
        public short? LAND_USE { get; set; }
        public short? Parcel_Status { get; set; }
        public short? Execution_Status { get; set; }
        public short? Parcel_Ownership { get; set; }
        public short? Ownership_Document_Type { get; set; }
        public string? Ownership_document_date { get; set; }
        public string? Ownership_Document_Number { get; set; }
        public decimal? Ownership_Document_Area { get; set; }
        public decimal? Parcel_Area { get; set; }
        public short? Surveying_Status { get; set; }
        public short? AMPUTION_Statues { get; set; }
        public short? Realstate_Evaution_Status { get; set; }
        public short? Realstate_Evaluation_Year { get; set; }
        public string? PLAN_NO { get; set; }
        public string? Parcel_No { get; set; }
        public short? Urban_Space_Status { get; set; }
        public short? Urban_Area_Status { get; set; }
        public short? Investment_status { get; set; }
        
        public string? North { get; set; }
        public string? EAST { get; set; }
        public string? NOTE { get; set; }
        public short? registered { get; set; }

        

    }
}
