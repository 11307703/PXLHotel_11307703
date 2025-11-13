using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace PXLHotel_11307703.Models
{
    public class Hotel
    {
        
        public int HotelId { get; set; }

        [StringLength(50)]
        public string HotelName { get; set; }

        [StringLength(2)]
        public string HotelCountry { get; set; }

        public ICollection<HotelRoom>? HotelRooms { get; set; }
    }
}
