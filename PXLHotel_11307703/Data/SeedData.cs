using Microsoft.EntityFrameworkCore;
using PXLHotel_11307703.Models;

namespace PXLHotel_11307703.Data
{
    public class SeedData
    {

        public static void EnsurePopulated(WebApplication app)
        {
            try
            {
                using (var scope = app.Services.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<HotelDbContext>();
                    if (context.Database.CanConnect())
                    {
                        if (!context.Hotels.Any() && !context.HotelRooms.Any())
                        {
                            var mirage = new Hotel
                            {
                                HotelName = "Mirage",
                                HotelCountry = "BE",
                                HotelRooms = new List<HotelRoom>
                                {
                                    new HotelRoom { HotelRoomNumber = 13, HotelRoomName = "Dracula" },
                                    new HotelRoom { HotelRoomNumber = 14, HotelRoomName = "Scream" }
                                }
                            };

                             var piramide = new Hotel
                             {
                                HotelName = "Piramide",
                                HotelCountry = "NL",
                                HotelRooms = new List<HotelRoom>
                                {
                                    new HotelRoom { HotelRoomNumber = 13, HotelRoomName = "Dracula" },
                                    new HotelRoom { HotelRoomNumber = 14, HotelRoomName = "London Bridge" }
                                }
                             };
                            context.AddRange(mirage, piramide);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        context.Database.Migrate();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


    }
}
