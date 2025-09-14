using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DAL_Map
{
    public class TBL_CLUB_INVESTMENT_STATUS
    {
        [Key]
        public int OBJECTID { get; set; }
        public short? Parcel_Id { get; set; }
        public string? Club_Name { get; set; }
        public string? Investments { get; set; }
        public string? Investment_Plans { get; set; }
        public string? Investability { get; set; }
        public string? Type_Investment_Activity { get; set; }
        public string? end_Investment { get; set; }
        public string? rented_eye { get; set; }
        public string? eye_Area { get; set; }
        public decimal? Annual_Income { get; set; }
        public string? Investor { get; set; }
    }
}
