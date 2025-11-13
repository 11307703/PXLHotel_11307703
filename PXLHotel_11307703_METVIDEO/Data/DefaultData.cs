using Microsoft.EntityFrameworkCore;
using PXLHotel_11307703_METVIDEO.Models;
using System;

namespace PXLHotel_11307703_METVIDEO.Data
{
    public class DefaultData
    {
        /// <summary>
        /// Voer de seeding uit.
        /// </summary>
        public static async Task CreateDefaultDataAsync(HotelDbContext db)
        {
            // Waarom Migrate? Als de DB nog niet bestaat, maakt EF ze aan.
            await db.Database.MigrateAsync();

            // Bestaat er al een hotel? Dan hebben we al eens ge-seed; exit.
            if (await db.Hotels.AnyAsync()) return;

            // 1) Eerst de hotels toevoegen en saven => zo krijgen ze een geldige HotelId.
            var hotel1 = new Hotel { HotelName = "Mirage", HotelCountry = "BE" };
            var hotel2 = new Hotel { HotelName = "Piramide", HotelCountry = "NL" };

            db.Hotels.AddRange(hotel1, hotel2);
            await db.SaveChangesAsync(); // <-- cruciaal voor de FK van rooms

            // 2) Daarna de kamers koppelen via de verkregen HotelId.
            CreateHotelRoom(db, hotel1.HotelId, "Dracula", 13);
            CreateHotelRoom(db, hotel1.HotelId, "Scream", 14);
            CreateHotelRoom(db, hotel2.HotelId, "Dracula", 13);
            CreateHotelRoom(db, hotel2.HotelId, "London Bridge", 14);

            await db.SaveChangesAsync();
        }

        /// <summary>
        /// Hulpmethode: maakt een room record voor het opgegeven hotel.
        /// We geven de HotelId door (niet het object) om accidental tracking-issues te vermijden.
        /// </summary>
        private static void CreateHotelRoom(HotelDbContext db, int hotelId, string roomName, int roomNumber)
        {
            var room = new HotelRoom
            {
                HotelId = hotelId,               // FK naar bestaand hotel
                HotelRoomName = roomName,
                HotelRoomNumber = roomNumber
            };

            db.HotelRooms.Add(room);
        }
    }
}
