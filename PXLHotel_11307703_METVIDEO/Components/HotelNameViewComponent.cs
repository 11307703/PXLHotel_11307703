using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PXLHotel_11307703_METVIDEO.Data;
using System;

namespace PXLHotel_11307703_METVIDEO.Components
{
    /// <summary>
    /// Kleine component die alle hotelnamen ophaalt en als lijst links toont.
    /// Waarom async? Niet blokkeren tijdens DB-call.
    /// </summary>
    public class HotelNameViewComponent : ViewComponent
    {
        private readonly HotelDbContext _db;
        public HotelNameViewComponent(HotelDbContext db) => _db = db;

        public IViewComponentResult Invoke()
        {
            // We halen enkel wat we nodig hebben (Id + Name) en sorteren alfabetisch.
            var hotels =  _db.Hotels
                                  .Select(h => new { h.HotelId, h.HotelName })
                                  .OrderBy(h => h.HotelName);
                                  

            return View(hotels);
        }
    }
}
