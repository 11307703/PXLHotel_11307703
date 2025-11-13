using System.ComponentModel.DataAnnotations;

namespace PXLHotel_11307703.Models
{
    public class HotelRoom
    {
        public int HotelRoomId { get; set; }
        public int HotelId { get; set; }
        [StringLength(25)]
        
        public string HotelRoomName { get; set; }

        [Range(10,100)]
        public int HotelRoomNumber { get; set; }

        public Hotel? Hotel { get; set; }
    }
}
