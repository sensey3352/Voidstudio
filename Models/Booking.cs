using System.ComponentModel.DataAnnotations;

namespace VoidStudio.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Phone { get; set; }

        public string TattooIdea { get; set; }

        [DataType(DataType.Date)]
        public DateTime BookingDate { get; set; }
    }
}
