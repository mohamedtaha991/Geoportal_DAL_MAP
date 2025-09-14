using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DAL_Map
{
    public class MapDbContext : DbContext
    {
        public MapDbContext(DbContextOptions<MapDbContext> options)
    : base(options)
        {

        }
        public DbSet<PARCEL> PARCEL { get; set; }
        public DbSet<TBLCLUB_EXPENSE_ANALYSIS> TBLCLUB_EXPENSE_ANALYSIS { get; set; }
        public DbSet<TBL_REGISTERED_PLAYER> TBL_REGISTERED_PLAYER { get; set; }
        public DbSet<TBL_CLUB_INVESTMENT_STATUS> TBL_CLUB_INVESTMENT_STATUS { get; set; }
        public DbSet<TBL_REGISTERED_ACTIVE_SPORTS_ACTIVITIES> TBL_REGISTERED_ACTIVE_SPORTS_ACTIVITIES { get; set; }
        public DbSet<TBL_FINANCIAL_STATUS_REVENUE_ANALYSIS> TBL_FINANCIAL_STATUS_REVENUE_ANALYSIS { get; set; }
        public DbSet<TBL_CLUB_INFORMATION> TBL_CLUB_INFORMATION { get; set; }
        public DbSet<VW_Parcels> VW_Parcels { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<VW_Parcels>(e =>
            {
                e.HasNoKey();             // Required for views
                e.ToView("VW_Parcels");   // Map to the actual view
            });




        }

    }
}
