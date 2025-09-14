using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DAL_Map
{
    public class TBL_REGISTERED_ACTIVE_SPORTS_ACTIVITIES
    {
        [Key]
        public int OBJECTID { get; set; }
        public short? Parcel_Id { get; set; }
        public string Club_Name { get; set; }
        public string Regester_Sport { get; set; }
    }
}
