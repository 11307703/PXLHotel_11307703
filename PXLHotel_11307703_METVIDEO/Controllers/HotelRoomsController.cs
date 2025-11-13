using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PXLHotel_11307703_METVIDEO.Data;
using PXLHotel_11307703_METVIDEO.Models;

namespace PXLHotel_11307703_METVIDEO.Controllers
{
    public class HotelRoomsController : Controller
    {

        private HotelDbContext _context;

        public HotelRoomsController(HotelDbContext context)
        {
            _context = context;
        }
        // GET /HotelRooms/Create
        // Waarom SelectList? We hebben een dropdown nodig om de kamer aan een hotel te koppelen.
        public async Task<IActionResult> Create()
        {
            ViewBag.HotelId = new SelectList(await _context.Hotels.OrderBy(h => h.HotelName).ToListAsync(),
                                             "HotelId",
                                             "HotelName");
            return View();
        }

        // POST /HotelRooms/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HotelRoom model)
        {
            if (!ModelState.IsValid)
            {
                // dropdown opnieuw vullen wanneer validatie faalt
                ViewBag.HotelId = new SelectList(_context.Hotels, "HotelId", "HotelName", model.HotelId);
                return View(model);
            }

            _context.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Hotels");
        }
    }
}
