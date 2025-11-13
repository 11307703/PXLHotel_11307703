using Microsoft.EntityFrameworkCore;
using PXLHotel_11307703_METVIDEO.Models;

namespace PXLHotel_11307703_METVIDEO.Data
{
    public class HotelDbContext : DbContext
    {


        public HotelDbContext(DbContextOptions<HotelDbContext> options) :base(options)
        {
            
        }

        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<HotelRoom> HotelRooms { get; set; }

    }
}
