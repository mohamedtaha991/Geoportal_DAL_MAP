using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DAL_Map
{
    public class TBL_CLUB_INFORMATION
    {
        [Key]
        public int OBJECTID { get; set; }
        public string Classification_Club { get; set; }
        public string Age_Groupe { get; set; }
        public short    ? Parcel_Id { get; set; }
        public decimal? Improiled_Space { get; set; }
        public decimal? External_Stadiums { get; set; }
        public decimal? Space_Building { get; set; }
        public short? Gym { get; set; }
        public short? Hall { get; set; }
        public short? External_Club { get; set; }
        public short? Football_Field { get; set; }
       public short? Service_Bulding { get; set; }
    }
}
