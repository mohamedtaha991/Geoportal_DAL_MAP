using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DAL_Map
{
    public class TBLCLUB_EXPENSE_ANALYSIS
    {
        [Key]
        public int OBJECTID { get; set; }
        public short? Parcel_Id { get; set; }
        public string field_Name { get; set; }
        public decimal? Wages_Beneft { get; set; }
        public decimal? Office_Supplis { get; set; }
        public decimal? Activities_Expenses { get; set; }
        public decimal? Facilities_Service { get; set; }
        public decimal? Rent_Clubs { get; set; }
        public decimal? Maintenance_Restoration { get; set; }
    }
}
