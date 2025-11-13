using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using PXLHotel_11307703_METVIDEO.Data;
using System.Text;

namespace PXLHotel_11307703_METVIDEO.TagHelpers
{
    // You may need to install the Microsoft.AspNetCore.Razor.Runtime package into your project
    [HtmlTargetElement("hotel")]
    public class HotelTagHelper : TagHelper
    {

        private HotelDbContext _context;

        public HotelTagHelper(HotelDbContext context)
        {
            _context = context;
        }

        // Attribuut op de tag: <hotel hotel-id="...">
        [HtmlAttributeName("hotel-id")]
        public int HotelId { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {

            // We vervangen de <hotel> tag volledig door onze eigen HTML
            output.TagName = null;

            // Data ophalen + kamers (Include) zodat we geen tweede query nodig hebben
            var hotel = _context.Hotels
                .Include(h => h.HotelRooms)
                .FirstOrDefault(h => h.HotelId == HotelId);

            if (hotel == null)
            {
                output.Content.SetHtmlContent("<div class='alert alert-warning'>Hotel not found.</div>");
                return;
            }

            // HTML opbouwen zoals in je screenshot: Bootstrap card met titel, subtitel en lijstje
            var sb = new StringBuilder();

            // ... in ProcessAsync, vervang het stuk waar de StringBuilder HTML schrijft:
            sb.AppendLine("<div class=\"card m-2 p-2\" style=\"width: 18rem;\">");
            sb.AppendLine("  <div class=\"card-body\">");

            // Titel = HotelName (zonder landcode erachter, zoals in de figuur)
            // Subtitel = "Country: XX"
            sb.AppendLine($"    <h5 class=\"card-title\">{hotel.HotelName}</h5>");
            sb.AppendLine($"    <h6 class=\"card-subtitle mb-2 text-muted\">Country: {hotel.HotelCountry}</h6>");

            foreach (var r in hotel.HotelRooms.OrderBy(r => r.HotelRoomNumber))
            {
                // "13 - HotelRoomName ..."
                sb.AppendLine($"    <p class=\"card-text\">{r.HotelRoomNumber} - {r.HotelRoomName}</p>");
            }

            sb.AppendLine("  </div>");
            sb.AppendLine("</div>");


            output.Content.SetHtmlContent(sb.ToString());
        }
    }
}
