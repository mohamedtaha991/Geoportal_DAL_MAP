using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DAL_Map
{
    public class TBL_FINANCIAL_STATUS_REVENUE_ANALYSIS
    {
        [Key]
        public int OBJECTID { get; set; }
        public short? Parcel_Id { get; set; }
        public string Club_Name { get; set; }
        public decimal? Support_Minstry_Sport { get; set; }
        public decimal? Support_Federation { get; set; }
        public decimal? Subscriptions_Member { get; set; }
        public decimal? Investment_income { get; set; }
        public decimal? Other_Revenus { get; set; }
    }
}
