using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PXLHotel_11307703.Data;
using PXLHotel_11307703.Models;

namespace PXLHotel_11307703.Controllers
{
    public class HotelController : Controller
    {

        private HotelDbContext _context;

        public HotelController(HotelDbContext context)
        {
            _context = context;
        }
        public IActionResult Create()
        {
            Hotel hotel = new Hotel();
            ViewBag.CountryList = new SelectList(new[] { "BE", "NL" }); 
            return View(hotel);
        }
        [HttpPost]
        public IActionResult Create(Hotel hotel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Hotels.Add(hotel);
                    _context.SaveChanges();

                    var room = new HotelRoom()
                    {
                        HotelId = hotel.HotelId,
                        HotelRoomNumber = 13,
                        HotelRoomName = "Dracula"
                    };
                    _context.HotelRooms.Add(room);
                    _context.SaveChanges();
                    return RedirectToAction("Index", "Home");

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Invalid Data! " + ex.Message.Substring(50));
                }
            }
            return View();
        }


    }
}
