using System.ComponentModel.DataAnnotations;

namespace PXLHotel_11307703_METVIDEO.Models
{
    public class HotelRoom
    {
        public int HotelRoomId { get; set; }

        
        public int HotelId { get; set; }
        public Hotel? Hotel { get; set; }
        [Required, StringLength(25)]
        public string HotelRoomName { get; set; }
        public int HotelRoomNumber { get; set; }
    }
}
