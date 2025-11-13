using System.ComponentModel.DataAnnotations;

namespace PXLHotel_11307703_METVIDEO.Models
{
    public class Hotel
    {
        public int HotelId { get; set; }

        [Required, StringLength(50)]
        public string HotelName { get; set; }

        [Required, StringLength(2)]
        public string HotelCountry { get; set; }

        public ICollection<HotelRoom>? HotelRooms { get; set; }
    }
}
