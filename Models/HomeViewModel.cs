using System.Collections.Generic;
namespace VoidStudio.Models
{
    public class HomeViewModel
    {

        public List<TattooWork> TattooWorks { get; set; }
        public List<Artist> Artists { get; set; }
        public List<Review> Reviews { get; set; }
        public List<Booking> Bookings { get; set; }
    }
}
