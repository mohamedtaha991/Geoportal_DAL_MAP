using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DAL_Map
{
    public class TBL_REGISTERED_PLAYER
    {
        [Key]
        public int OBJECTID { get; set; }
        public string Club_Name { get; set; }
        public decimal? Soccer { get; set; }
        public decimal? Basketball { get; set; }
        public decimal? Footbal_Tennis { get; set; }
        public decimal? Ground_Tennis { get; set; }
        public decimal? Strong_Games { get; set; }
        public decimal? Weigh_Lifting { get; set; }
        public decimal? Judo_Combat_Sport { get; set; }
        public decimal? Taekwondo_Martial_Mathematics { get; set; }
        public decimal? Bicycle { get; set; }
        public decimal? Chess { get; set; }
        public decimal? Squash { get; set; }
        public decimal? Flying_Feather { get; set; }
        public decimal? Electronic_Sport { get; set; }
        public decimal? Billiards { get; set; }
        public short? Parcel_Id { get; set; }
        public string? Swimming { get; set; }
        public string? Boxing { get; set; }
        public string? Darts_Games { get; set; }
        public string? Table_Tennis { get; set; }
        public short? Flying_bool { get; set; }
        public short? Karate { get; set; }

        public short? Total_player { get; set; }
        
    }
}
