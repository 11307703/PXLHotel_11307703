using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PXLHotel_11307703_METVIDEO.Data;
using PXLHotel_11307703_METVIDEO.Models;

namespace PXLHotel_11307703_METVIDEO.Controllers
{
    public class HotelsController : Controller
    {

        private HotelDbContext _context;

        public HotelsController(HotelDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var hotels = _context.Hotels
                         .Include(h => h.HotelRooms)
                         .OrderBy(h => h.HotelName);
            return View(hotels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var hotel = await _context.Hotels
                                 .Include(h => h.HotelRooms)
                                 .FirstOrDefaultAsync(h => h.HotelId == id);

            if (hotel == null) return NotFound();
            return View(hotel);
        }

        // GET /Hotels/Create
        // Waarom aparte GET? Om een leeg formulier te tonen (post/redirect/get patroon).
        public IActionResult Create()
        {
            return View();
        }

        // POST /Hotels/Create
        // Waarom [ValidateAntiForgeryToken]? Beveiliging tegen CSRF bij formulieren.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Hotel model)
        {
            if (!ModelState.IsValid) return View(model);

            _context.Hotels.Add(model);
            await _context.SaveChangesAsync(); // model.HotelId is nu gezet

            // Bestaat de default kamer al (Dracula/13) voor dit hotel? Dan niets doen.
            var exists = await _context.HotelRooms
                .AnyAsync(r => r.HotelId == model.HotelId
                            && r.HotelRoomNumber == 13
                            && r.HotelRoomName == "Dracula");

            if (!exists)
            {
                _context.HotelRooms.Add(new HotelRoom
                {
                    HotelId = model.HotelId,
                    HotelRoomNumber = 13,
                    HotelRoomName = "Dracula"
                });
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
